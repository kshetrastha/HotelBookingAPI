namespace hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects
{
    public class HotelBeddingsDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool IsProvided { get; set; }
        public Guid BeddingTypeId { get; set; }
        public Guid HotelDetailsId { get; set; }
        public Guid RoomTypeId { get; set; }
    }
}
