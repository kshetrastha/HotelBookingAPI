using AutoMapper;
using hotelBooking.Application.Common.AppSession;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.Common;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Booking.DatabaseModel;
using hotelBooking.Shared.Enumerations;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using MediatR;

namespace hotelBooking.Application.Features.Client.Command.CreateBooking
{
    public class CreateBookingCommandHandler : IRequestHandler<CreateBookingCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        private readonly IUtilitiesService _utilitiesService;
        private readonly ICurrentUser _currentUser;
        private double userLoyaltyAmount = 0;
        public CreateBookingCommandHandler(IRepositoryManager repository, IMapper mapper, IUtilitiesService utilitiesService, ICurrentUser currentUser)
        {
            _repository = repository;
            _mapper = mapper;
            _utilitiesService = utilitiesService;
            _currentUser = currentUser;
        }

        public async Task<ResponseModel<string>> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if (!ValidLoyaltyAmount(request))
                    return new ResponseModel<string>(false, "Cannot use specified loyalty point.", string.Empty);

                var data = _mapper.Map<BookingDetail>(request);
                data.ContactPerson.UserId = _currentUser.GetUserId();
                data.BookingStatus = BookingStatusEnum.Hold;
                data.PaymentStatus = PaymentStatusEnum.Pending;
                data.Service = TransactionForEnum.HotelBooking;
                data.ServiceId = request.RoomList.FirstOrDefault().HotelId;
                data.DiscountAmount = (decimal)userLoyaltyAmount;
                data.TotalAmount = (decimal)request.RoomList.Sum(x => x.PriceSelected);

                var BookingNumber = _utilitiesService.GenerateBookingNumber("HB");
                while (_repository.bookingDetailRepository.FindByCondition(x => x.BookingNumber == BookingNumber, false).Any())
                {
                    BookingNumber = _utilitiesService.GenerateBookingNumber("HB");
                }
                data.BookingNumber = BookingNumber;
                if (data.RoomList != null && data.RoomList.Any())
                    foreach (var item in data.RoomList.Select((value, i) => new { Index = i, Value = value }))
                    {
                        for (int i = 0; i < item.Value.NoOfRoom; i++)
                        {
                            var roomData = request.PAX.Where(x => x.RoomNumber == (item.Index+1)).Select(x=> new BookedRoomDetail()
                            {
                                Adult = x.Adult,
                                RoomNumber = x.RoomNumber,
                                Child = x.Child,
                                UserList = request.PAXDetail.Where(y=> y.RoomNumber == x.RoomNumber && !string.IsNullOrWhiteSpace(y.FullName)).Select(y => new BookingUserDetail()
                                {
                                    FullName = y.FullName,
                                    Country = y.Country
                                }).ToList()
                            });
                            item.Value.BookedRoomDetail = roomData.ToList();
                        }
                    }
                _repository.bookingDetailRepository.Create(data);
                await _repository.bookingDetailRepository.StartCancelAfterLimitJob(data.BookingNumber);

                await _repository.SaveAsync();

                return new ResponseModel<string>(true, "Booking created successfully", data.BookingNumber);
            }
            catch (Exception ex)
            {
                return new ResponseModel<string>(false, ex.Message, string.Empty);
            }
        }

        private bool ValidLoyaltyAmount(CreateBookingCommand model)
        {
            var userLoyaltyPoint = (double)_currentUser.GetLoyaltyPoint();
            var totalPrice = model.RoomList.Sum(x => x.PriceSelected);
            userLoyaltyAmount = GetLoyaltyAmount(model);
            if (model.UseLoyaltyPoint == LoyaltyDropdown.UsePoint)
            {
                if (userLoyaltyPoint < model.LoyaltyPoint)
                    return false;
            }
            return totalPrice >= userLoyaltyAmount;
        }

        private double GetLoyaltyAmount(CreateBookingCommand model)
        {
            var userLoyaltyPoint = (double)_currentUser.GetLoyaltyPoint();
            double useLoyaltyAmount = 0;
            if (model.UseLoyaltyPoint == LoyaltyDropdown.UseAll)
                return useLoyaltyAmount = userLoyaltyPoint;
            else if (model.UseLoyaltyPoint == LoyaltyDropdown.UsePoint)
                return useLoyaltyAmount = model.LoyaltyPoint;
            return useLoyaltyAmount;
        }

    }
}
