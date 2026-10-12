namespace Application.Models.SuperAdmin.Booking.UserBooking
{
    public class SelectedHotelRoomDto
    {
        public Guid BeddingRoomTypeMatrixId { get; set; }
        public Guid RatePlanId { get; set; }
        public Guid HotelId { get; set; }
        public Guid HotelRoomTypeId { get; set; }
        public int NoOfRoom { get; set; }
        public string RoomName { get; set; }
        public string? HotelName { get; set; }
        public double PriceSelected { get; set; }
    }
}
