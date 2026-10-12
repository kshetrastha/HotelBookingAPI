namespace hotelBooking.Domain.Entities.Client.DataTransferObjects
{
    public class RoomDetailSearchDto
    {
        public Guid Id { get; set; }
        public Guid HotelRoomTypeId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<FacilitiesSearchDto> Amenities { get; set; }
        public List<FacilitiesSearchDto> Facilities { get; set; }
        public List<RoomAttributes> Attributes { get; set; }
        public List<ImageSearchDto> Images { get; set; }
    }

    public class RoomAttributes
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
