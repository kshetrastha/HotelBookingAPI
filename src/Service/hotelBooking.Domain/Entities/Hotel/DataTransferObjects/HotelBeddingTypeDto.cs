namespace hotelBooking.Domain.Entities.Hotel.DataTransferObjects
{
    public class HotelBeddingTypeDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool IsProvided { get; set; }
        public Guid HotelRoomTypeId { get; set; }
        public Guid BeddingTypeId { get; set; }
    }
}
