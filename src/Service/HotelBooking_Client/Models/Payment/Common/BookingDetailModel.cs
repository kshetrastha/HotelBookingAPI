using HotelBooking_Client.Enum;
using HotelBooking_Client.Models.Hotel;

namespace HotelBooking_Client.Models.Payment.Common
{
    public class BookingDetailModel : BasicHotelSearchModel
    {
        public Guid Id { get; set; }
        public decimal TotalAmount { get; set; }
        public string BookingNumber { get; set; }
        public BookingStatusEnum BookingStatus { get; set; }
        public PaymentStatusEnum PaymentStatus { get; set; }
        public ContactPersonDetailDto ContactPerson { get; set; } = new();
        public List<SelectedHotelRoomDto> RoomList { get; set; } = new();
    }
}
