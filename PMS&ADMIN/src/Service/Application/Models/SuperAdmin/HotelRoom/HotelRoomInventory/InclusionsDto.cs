namespace Application.Models.SuperAdmin.HotelRoom.HotelRoomInventory
{
    public class InclusionsDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public Guid BeddingRoomTypeMatrixId { get; set; }
    }
}
