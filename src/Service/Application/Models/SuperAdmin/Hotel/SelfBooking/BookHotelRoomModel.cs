namespace Application.Models.SuperAdmin.Hotel.SelfBooking
{
    public class BookHotelRoomModel
    {
        public Guid BeddingRoomTypeMatrixId { get; set; }
        public Guid RatePlanId { get; set; }
        public Guid HotelId { get; set; }
        public Guid HotelRoomTypeId { get; set; }
        public int NoOfRoom { get; set; }
        public string RoomName { get; set; }
        public double Amount { get; set; }
    }
}
