namespace Application.Models.SuperAdmin.HotelRoom.HotelRoomInventory
{
    public class InventoryConfigurationDto
    {
        public Guid Id { get; set; }
        public Guid BeddingRoomTypeMatrixId { get; set; }
        public int Adult { get; set; }
        public int Child { get; set; }
        public int AdultEB { get; set; }
        public int ChildEB { get; set; }
    }
}
