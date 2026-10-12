using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.TravelPrologue;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Models.TravelPrologue;
using hotelBooking.Domain.Entities.Booking.DatabaseModel;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using hotelBooking.Shared.ResponseMessage;
using hotelBooking.Shared.TravelPrologueModel;
using MediatR;
using System.Text.Json;

namespace hotelBooking.Application.Features.TravelPrologue.Queries.GetBookingDetails
{
    public class GetBookingDetailsTP : IRequest<ResponseModel<ExendedBookingDetailDto>>
    {
        public string BookingId { get; set; }
    }
    public class GetBookingDetailsHandler : IRequestHandler<GetBookingDetailsTP, ResponseModel<ExendedBookingDetailDto>>
    {
        private readonly IRepositoryManager _repository;
        private readonly ITravelPrologueService _travelPrologueService;

        public GetBookingDetailsHandler(IRepositoryManager repository, ITravelPrologueService travelPrologueService)
        {
            _repository = repository;
            _travelPrologueService = travelPrologueService;
        }

        public async Task<ResponseModel<ExendedBookingDetailDto>> Handle(GetBookingDetailsTP request, CancellationToken cancellationToken)
        {

            var orderId = request.BookingId;

            var firstDashIndex = orderId.IndexOf('-');
            if (firstDashIndex <= 0 || firstDashIndex == orderId.Length - 1)
            {
                throw new Exception("Invalid order id format.");
            }

            var prefix = orderId.Substring(0, firstDashIndex); // TP
            var idPart = orderId.Substring(firstDashIndex + 1);
            if (!Guid.TryParse(idPart, out var entityId))
            {
                throw new Exception("Invalid entity id in order id.");
            }
            var bookins = _repository.bookingOrderRepository.FindById(entityId);
            var bookingdetails = _repository.bookingResponseLogRepository.FindByCondition(a => a.BookingOrderId == bookins.Id.ToString(), true).FirstOrDefault();
            var contactPerson = JsonSerializer.Deserialize<Shared.TravelPrologueModel.ContactPersonDetailDto>(bookins.ContactPersonJson, new JsonSerializerOptions
            {
                PropertyNamingPolicy = null,
                WriteIndented = true
            });
            BookHotelRequestModel? rooms = JsonSerializer.Deserialize<BookHotelRequestModel>(bookins.SelectedRoomJson, new JsonSerializerOptions
            {
                PropertyNamingPolicy = null,
                WriteIndented = true
            });
            if (rooms == null)
                throw new Exception("Invalid entity id in order id.");
            if (bookingdetails == null)
            {
                if (bookins.PaymentStatus == (int)PaymentStatusEnum.Failed)
                {
                    throw new Exception($"Your payment failed. Try again later");

                }
                if (bookins.BookingStatus == (int)TravelAffiliateBookingStatus.Canceled)
                    return new ResponseModel<ExendedBookingDetailDto>
                    {
                        Succeeded = false,
                        Message = $"Booking failed. Contact support if already paid"
                    };
            }
            if (bookins.BookingStatus != (int)TravelAffiliateBookingStatus.Confirmed || bookins.BookingStatus != (int)TravelAffiliateBookingStatus.Canceled)
            {
                var detailsFromAPi = await _travelPrologueService.GetBookingDetails(bookingdetails?.BookingRef ?? "".ToString());
                if (detailsFromAPi != null && detailsFromAPi.IsSuccess && detailsFromAPi.Booking.BookingStatus == "Confirmed")
                {
                    bookins.BookingStatus = (int)TravelAffiliateBookingStatus.Confirmed;
                    if (bookingdetails != null) { bookingdetails.Status = "Success"; _repository.bookingResponseLogRepository.Update(bookingdetails); }
                    _repository.bookingOrderRepository.Update(bookins);
                    await _repository.SaveAsync();
                }
                else if (detailsFromAPi != null && detailsFromAPi.IsSuccess && detailsFromAPi.Booking.BookingStatus == "Cancelled")
                {
                    bookins.BookingStatus = (int)TravelAffiliateBookingStatus.Canceled;
                    if (bookingdetails != null) { bookingdetails.Status = "Failed"; _repository.bookingResponseLogRepository.Update(bookingdetails); }
                    _repository.bookingOrderRepository.Update(bookins);
                    await _repository.SaveAsync();
                }

            }

            var bookingAPIResponse = JsonSerializer.Deserialize<TPHotelCheckoutModel>(bookins.RoomInfo, new JsonSerializerOptions
            {
                PropertyNamingPolicy = null,
                WriteIndented = true
            });

            var data = new ExendedBookingDetailDto
            {
                Id = bookins.Id,
                BookingStatus = (BookingStatusEnum)bookins.BookingStatus,
                CheckInDate = DateOnly.FromDateTime(bookins.CheckinDate),
                CheckOutDate = DateOnly.FromDateTime(bookins.CheckoutDate),
                Room = rooms.Travellers.Select(a => a.InRoomNo).Distinct().Count(),
                Adult = rooms.Travellers.Where(a => a.TravellerType == "Adult").Count(),
                Child = rooms.Travellers.Where(a => a.TravellerType == "Adult").Count(),
                BookingNumber = bookingdetails.BookingRef ?? "",
                TotalAmount = bookins.Amount + bookins.Surcharge,
                DiscountAmount = 0.00m,
                PaidAmount = bookins.PaymentStatus == (int)PaymentStatusEnum.Paid ? bookins.Amount + bookins.Surcharge : 0.00m,
                ContactPerson = new Domain.Entities.Client.DataTransferObjects.ContactPersonDetailDto
                {
                    FullName = contactPerson?.FullName ?? "",
                    Email = contactPerson?.Email ?? "",
                    PhoneNumber = contactPerson?.PhoneNumber ?? "",
                    AddressLine1 = contactPerson?.AddressLine1 ?? "",
                    AddressLine2 = contactPerson?.AddressLine2 ?? "",
                    State = contactPerson?.State ?? "",
                    ZipCode = contactPerson?.ZipCode ?? "",
                    SpecialRequests = contactPerson?.SpecialRequests
                },
                RoomList = new()
            };

            var hotel = bookingAPIResponse?.roomList.FirstOrDefault()?.RoomRates.FirstOrDefault();

            if (bookingAPIResponse?.roomList != null)
            {
                foreach (var room in bookingAPIResponse.roomList)
                {
                    var Roomrates = room.RoomRates.Select(a =>
                                    a.PriceBreakDown.FirstOrDefault(a =>

                                    a.RoomCode == room.RoomCode

                                    )).FirstOrDefault();
                    data.RoomList.Add(new HotelRoomWithDetailDto
                    {
                        HotelName = room.RoomRates.FirstOrDefault()?.HotelName,
                        RoomName = $"{Roomrates?.RoomCategory} / {Roomrates?.RoomType}",
                        NoOfRoom = room.numberOfRooms,
                        PriceSelected = Roomrates?.TotalCostInclusive ?? 0 * room.numberOfRooms,
                    });

                }

            }

            return new ResponseModel<ExendedBookingDetailDto>()
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };

        }
    }
}
