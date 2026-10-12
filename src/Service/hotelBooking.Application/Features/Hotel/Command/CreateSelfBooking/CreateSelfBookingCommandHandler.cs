using AutoMapper;
using hotelBooking.Application.Common.AppSession;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.Common;
using hotelBooking.Application.Contracts.Infrastructure.Email;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Client.Queries.BookingDetail;
using hotelBooking.Application.Features.Hotel.Command.HotelTransationHandler;
using hotelBooking.Application.Features.Payment.Command.CreateTransactionLog;
using hotelBooking.Application.Features.Users.Commands.UserTransationHandler;
using hotelBooking.Domain.Entities.Booking.DatabaseModel;
using hotelBooking.Shared.Enumerations;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using hotelBooking.Shared.Enumerations.Extension;
using hotelBooking.Shared.Enumerations.GlobalSettingEnumeration;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.CreateSelfBooking
{
    public class CreateSelfBookingCommandHandler : IRequestHandler<CreateSelfBookingCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        private readonly IUtilitiesService _utilitiesService;
        private readonly ICurrentUser _currentUser;
        private readonly IMediator _mediator;
        private readonly IBookingEmailService _emailService;
        private BookingDetail data = new();
        private decimal comissionPercentage = 0;
        private decimal hotelAmount = 0;
        public CreateSelfBookingCommandHandler(IRepositoryManager repository, IMapper mapper, IUtilitiesService utilitiesService, ICurrentUser currentUser,
            IMediator mediator, IBookingEmailService emailService)
        {
            _repository = repository;
            _mapper = mapper;
            _utilitiesService = utilitiesService;
            _currentUser = currentUser;
            _mediator = mediator;
            _emailService = emailService;
        }

        public async Task<ResponseModel<string>> Handle(CreateSelfBookingCommand request, CancellationToken cancellationToken)
        {
            var BookingNumber = _utilitiesService.GenerateBookingNumber("HB");
            while (_repository.bookingDetailRepository.FindByCondition(x => x.BookingNumber == BookingNumber, false).Any())
                BookingNumber = _utilitiesService.GenerateBookingNumber("HB");

            request.RoomList.ForEach(x => x.PriceSelected = (x.NoOfRoom * x.Amount));
            data = _mapper.Map<BookingDetail>(request);
            data.BookingDetailList = new();

            // Adding Booking List
            var det = new BookingDetailList();
            det.Amount = request.PaidAmount;
            det.PaymentStatus = request.PaymentStatus;
            data.BookingDetailList.Add(det);

            data.ContactPerson.UserId = _currentUser.GetUserId();
            data.BookingStatus = BookingStatusEnum.Confirmed;
            data.PaymentStatus = request.PaymentStatus;
            data.DiscountAmount = 0;
            data.TotalAmount = (decimal)request.RoomList.Sum(x => x.PriceSelected);
            data.PaidAmount = request.PaidAmount;
            data.Service = TransactionForEnum.HotelBooking;
            data.ServiceId = request.HotelDetailsId;

            //Upload Document List
            data.BookingNumber = BookingNumber;
            _repository.bookingDetailRepository.Create(data);

            await _repository.SaveAsync();
            await InitializeCommissionPercentage(request.HotelDetailsId);
            await HandleUserTransaction();
            await HandleHotelTransaction(request.HotelDetailsId);
            await HandleTransactionLog();
            await HandleAllotment();
            //await SendEmailToUser();
            return new ResponseModel<string>(true, "Booking created successfully", data.BookingNumber);
        }

        public async Task InitializeCommissionPercentage(Guid hotelId)
        {
            var hotelConfiguration = _repository.hotelConfigurationRepository.FindByCondition(x => x.HotelDetailsId == hotelId, false).FirstOrDefault();
            var globalComission = _repository.globalSettingRepository.Get(GlobalSettingEnum.DefaultCommission);
            comissionPercentage = globalComission != null ? decimal.Parse(globalComission.Value)
                : decimal.Parse(GlobalSettingEnum.DefaultCommission.GetDisplayDescription());
            if (hotelConfiguration is not null && !string.IsNullOrWhiteSpace(hotelConfiguration.SenangPayMerchantId))
            {
                var hotelComission = _repository.hotelCommissionRepository.FindByCondition(x => x.HotelDetailsId == hotelId, false).FirstOrDefault();
                string mwyAmount = string.Empty;
                if (hotelComission is not null)
                {
                    comissionPercentage = hotelComission.CommissionPercentage;
                    hotelAmount = data.TotalAmount * comissionPercentage;
                }
                else
                    hotelAmount = data.TotalAmount * comissionPercentage;
            }
            hotelAmount = data.TotalAmount * comissionPercentage;
        }

        public async Task HandleUserTransaction()
        {
            await _mediator.Send(new UserTransationCommand()
            {
                AspNetUserId = _currentUser.GetUserId().ToString(),
                BookingDetailId = data.Id,
                BookingNumber = data.BookingNumber,
                TotalAmount = data.TotalAmount,
                PaidAmount = data.PaidAmount,
                DiscountedAmount = data.DiscountAmount,
                PaymentStatus = data.PaymentStatus,
                TransactionFor = TransactionForEnum.HotelBooking,
                PointUsed = data.DiscountAmount,
                IsWalkIn = true
            });
        }

        public async Task HandleTransactionLog()
        {
            await _mediator.Send(new CreateTransactionLogCommand()
            {
                TransactionType = data.PaymentStatus == PaymentStatusEnum.Deposited ? TransactionType.Deposit : TransactionType.Payment,
                TransactionForType = TransactionForEnum.HotelBooking,
                Amount = data.PaidAmount,
                AspNetUserId = _currentUser.GetUserId().ToString(),
                BookingId = data.BookingNumber,
                PaymentGateway = PaymentGateway.WalkIn,
                Request = data.PaymentRequest ?? string.Empty,
                Remarks = $"Walk In Booking for {data.Adult} ADT and {data.Child} CHLD",
            });
        }

        public async Task HandleHotelTransaction(Guid hotelId)
        {
            await _mediator.Send(new HotelTransactionCommand()
            {
                BookingDetailId = data.Id,
                BookingNumber = data.BookingNumber,
                TotalAmount = data.TotalAmount,
                ComissionPercentage = comissionPercentage,
                PaymentStatus = data.PaymentStatus,
                HotelDetailsId = hotelId,
                HotelAmount = hotelAmount,
                Commission = (1 - comissionPercentage) * data.TotalAmount,
                IsWalkIn = true,
                CommissionStatus = PaymentStatusEnum.Pending,
            });
        }

        public async Task HandleAllotment()
        {
            var model = (await _mediator.Send(new BookingDetailQuery() { BookingId = data.BookingNumber })).Data;
            foreach (var item in model.RoomList)
            {
                var allotments = _repository.allotmentRepository.FindByCondition(x => x.RatePlanId == item.RatePlanId
                && x.BeddingRoomTypeMatrixId == item.BeddingRoomTypeMatrixId && x.Date >= model.CheckInDate && x.Date < model.CheckOutDate,
                true).ToList();
                allotments.ForEach(x => x.BookedRoom = x.BookedRoom + model.Room);
                await _repository.allotmentRepository.UpdateRangeAsync(allotments);
            }
        }

        public async Task SendEmailToUser()
        {
            var emailModel = await _repository.bookingDetailRepository.PrepareEmailModel(data.BookingNumber);
            await _emailService.BookingConfirmation(emailModel);
        }
    }
}
