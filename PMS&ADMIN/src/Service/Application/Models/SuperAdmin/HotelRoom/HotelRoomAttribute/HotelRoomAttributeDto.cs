namespace Application.Models.SuperAdmin.HotelRoom.HotelRoomAttribute
{
    public class HotelRoomAttributeDto
    {
        public Guid Id { get; set; }
        public Guid RoomAttributeId { get; set; }
        public Guid BeddingRoomTypeMatrixId { get; set; }
        public string? Name { get; set; }
        public bool IsProvided { get; set; }
    }
}
