namespace Application.Models.SuperAdmin.HotelRoom.RoomType
{
    public class HotelRoomTypeDetailModel
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int? RoomNumber { get; set; }
        public int? AvailableRooms { get; set; }
        public string? Description { get; set; }
        public Guid HotelDetailsId { get; set; }
    }
}
