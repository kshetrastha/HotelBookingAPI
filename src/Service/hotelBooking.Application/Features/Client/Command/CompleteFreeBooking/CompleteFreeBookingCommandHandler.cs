using hotelBooking.Application.Common.AppSession;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.Email;
using hotelBooking.Application.Contracts.Infrastructure.PaymentIntegrations;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Client.Queries.BookingDetail;
using hotelBooking.Application.Features.Hotel.Command.HotelTransationHandler;
using hotelBooking.Application.Features.Payment.Command.CreateTransactionLog;
using hotelBooking.Application.Features.Users.Commands.UserTransationHandler;
using hotelBooking.Domain.Entities.Booking.DataTransferObjects;
using hotelBooking.Shared.Enumerations;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using hotelBooking.Shared.Enumerations.Extension;
using hotelBooking.Shared.Enumerations.GlobalSettingEnumeration;
using MediatR;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace hotelBooking.Application.Features.Client.Command.CompleteFreeBooking
{
    public class CompleteFreeBookingCommandHandler : IRequestHandler<CompleteFreeBookingCommand, ResponseModel<string>>
    {
        private readonly ISenangPayService _senangPayService;
        private readonly IMediator _mediator;
        private readonly IRepositoryManager _repository;
        private readonly ICurrentUser _currentUser;
        private readonly IBookingEmailService _emailService;
        private BookingDetailDto model = new();
        private Domain.Entities.Booking.DatabaseModel.BookingDetail bookingDetail = new();
        private decimal hotelAmount = 0;
        private decimal comissionPercentage = 0;
        public CompleteFreeBookingCommandHandler(ISenangPayService senangPayService, IMediator mediator, IRepositoryManager repository, ICurrentUser currentUser, IBookingEmailService emailService)
        {
            _senangPayService = senangPayService;
            _mediator = mediator;
            _repository = repository;
            _currentUser = currentUser;
            _emailService = emailService;
        }

        public async Task<ResponseModel<string>> Handle(CompleteFreeBookingCommand request, CancellationToken cancellationToken)
        {
            model = (await _mediator.Send(new BookingDetailQuery() { BookingId = request.BookingNumber })).Data;
            bookingDetail = await _repository.bookingDetailRepository.FindByCondition(x => x.BookingNumber == model.BookingNumber, true).FirstOrDefaultAsync();
            Guid hotelId = model.RoomList.Select(x => x.HotelId).First();
            await SaveRequest();
            await HandleUserTransaction();
            await InitializeHotelParameter(hotelId);
            await HandleHotelTransaction(hotelId);
            await HandleAllotment();
            await _repository.SaveAsync();

            await SendEmailToUser();
            return new ResponseModel<string>() { Data = null, Succeeded = true, Message = "Booking completed!" };
        }

        public async Task HandleAllotment()
        {
            var model = (await _mediator.Send(new BookingDetailQuery() { BookingId = bookingDetail.BookingNumber })).Data;
            foreach (var item in model.RoomList)
            {
                var allotments = _repository.allotmentRepository.FindByCondition(x => x.RatePlanId == item.RatePlanId
                && x.BeddingRoomTypeMatrixId == item.BeddingRoomTypeMatrixId && x.Date >= model.CheckInDate && x.Date < model.CheckOutDate,
                true).ToList();
                allotments.ForEach(x => x.BookedRoom = x.BookedRoom + model.Room);
                await _repository.allotmentRepository.UpdateRangeAsync(allotments);
            }
            await _repository.SaveAsync();
        }

        public async Task SaveRequest()
        {
            bookingDetail.PaymentStatus = PaymentStatusEnum.Paid;
            bookingDetail.BookingStatus = BookingStatusEnum.Confirmed;
            bookingDetail.PaymentRequest = null;
            bookingDetail.PaidAmount = 0;
            _repository.bookingDetailRepository.Update(bookingDetail);
            var userDetail = await _repository.userDetailsRepository.GetUserDetailByIdAsync(_currentUser.GetUserId());
            userDetail.LoyaltyPoint -= bookingDetail.DiscountAmount;
            _repository.userDetailsRepository.Update(userDetail);
            await _repository.SaveAsync();
        }

        public async Task HandleUserTransaction()
        {
            await _mediator.Send(new UserTransationCommand()
            {
                AspNetUserId = _currentUser.GetUserId().ToString(),
                BookingDetailId = bookingDetail.Id,
                BookingNumber = bookingDetail.BookingNumber,
                TotalAmount = bookingDetail.TotalAmount,
                PaidAmount = bookingDetail.PaidAmount,
                DiscountedAmount = bookingDetail.DiscountAmount,
                PaymentStatus = PaymentStatusEnum.Paid,
                TransactionFor = TransactionForEnum.HotelBooking,
                PointUsed = bookingDetail.DiscountAmount
            });
        }

        public async Task InitializeHotelParameter(Guid hotelId)
        {
            var hotelConfiguration = await _repository.hotelConfigurationRepository.FindByCondition(x => x.HotelDetailsId == hotelId, true).FirstOrDefaultAsync();
            var globalComission = _repository.globalSettingRepository.Get(GlobalSettingEnum.DefaultCommission);
            comissionPercentage = globalComission != null ? decimal.Parse(globalComission.Value)
                : decimal.Parse(GlobalSettingEnum.DefaultCommission.GetDisplayDescription());
            if (hotelConfiguration is not null && !string.IsNullOrWhiteSpace(hotelConfiguration.SenangPayMerchantId))
            {
                var hotelComission = await _repository.hotelCommissionRepository.FindByCondition(x => x.HotelDetailsId == hotelId, true).FirstOrDefaultAsync();
                string mwyAmount = string.Empty;
                if (hotelComission is not null)
                {
                    comissionPercentage = hotelComission.CommissionPercentage;
                    hotelAmount = model.TotalAmount * comissionPercentage;
                }
                else
                    hotelAmount = model.TotalAmount * comissionPercentage;
            }
            hotelAmount = model.TotalAmount * comissionPercentage;
        }

        public async Task HandleHotelTransaction(Guid hotelId)
        {
            await _mediator.Send(new HotelTransactionCommand()
            {
                BookingDetailId = bookingDetail.Id,
                BookingNumber = bookingDetail.BookingNumber,
                TotalAmount = bookingDetail.TotalAmount,
                ComissionPercentage = comissionPercentage,
                PaymentStatus = PaymentStatusEnum.Pending,
                HotelDetailsId = hotelId,
                HotelAmount = hotelAmount,
                CommissionStatus = PaymentStatusEnum.Pending,
                IsWalkIn = false,
                Commission = 0
            });
        }

        public async Task SendEmailToUser()
        {
            var emailModel = await _repository.bookingDetailRepository.PrepareEmailModel(bookingDetail.BookingNumber);
            await _emailService.BookingConfirmation(emailModel);
        }
    }
}
