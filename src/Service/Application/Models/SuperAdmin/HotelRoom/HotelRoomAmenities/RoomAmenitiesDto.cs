namespace Application.Models.SuperAdmin.HotelRoom.HotelRoomAmenities
{
    public class HotelRoomAmenitiesDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool IsProvided { get; set; }
        public bool IsPaid { get; set; }
        public double? Price { get; set; }
        public Guid HotelRoomTypeId { get; set; }
        public Guid RoomAmenitiesId { get; set; }
    }
}
