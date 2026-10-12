namespace HotelBooking_Client.Models.Hotel
{
    public class RoomDetailSearchModel
    {
        public Guid Id { get; set; }
        public Guid HotelRoomTypeId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<FacilitiesSearchModel> Amenities { get; set; }
        public List<FacilitiesSearchModel> Facilities { get; set; }
        public List<RoomAttributes> Attributes { get; set; }
        public List<ImageSearchModel> Images { get; set; }
    }

    public class RoomAttributes
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
