using hotelBooking.Domain.Entities.RoomRates.DataTransferObjects;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetHotelCancellation.Model
{
    public class HotelCancellationDetailModel : HotelCancellationCreateModel
    {
        public Guid Id { get; set; }
        public string CancellationName { get; set; }
        public Guid HotelRoomTypeId { get; set; }
        public string RoomTypeName { get; set; }
    }
}
