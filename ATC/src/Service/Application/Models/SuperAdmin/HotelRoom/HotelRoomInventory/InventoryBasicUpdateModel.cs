namespace Application.Models.SuperAdmin.HotelRoom.HotelRoomInventory
{
    public class InventoryBasicUpdateModel
    {
        public Guid Id { get; set; }
        public Guid HotelBeddingTypeId { get; set; }
        public Guid HotelRoomTypeId { get; set; }
        public Guid HotelDetailsId { get; set; }
        public bool IsEnabled { get; set; }
        public bool IsActive { get; set; }
    }
}
