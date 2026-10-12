using Application.Enum;

namespace Application.Models.SuperAdmin.Booking.UserBooking
{
    public class BookingDetailModel
    {
        public Guid Id { get; set; }
        public int? Nationality { get; set; }
        public DateOnly CheckInDate { get; set; }
        public DateOnly CheckOutDate { get; set; }
        public int Room { get; set; }
        public int Adult { get; set; }
        public int Child { get; set; }
        public decimal TotalAmount { get; set; }
        public string BookingNumber { get; set; }
        public BookingStatusEnum BookingStatus { get; set; }
        public PaymentStatusEnum PaymentStatus { get; set; }
        public ContactPersonDetailDto ContactPerson { get; set; } = new();
        public List<SelectedHotelRoomDto> RoomList { get; set; } = new();
    }
}
