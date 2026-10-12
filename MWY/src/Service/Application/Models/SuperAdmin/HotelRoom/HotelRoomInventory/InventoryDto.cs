
namespace Application.Models.SuperAdmin.HotelRoom.HotelRoomInventory
{
    public class InventoryDto
    {
        public Guid Id { get; set; }
        public Guid HotelBeddingTypeId { get; set; }
        public Guid HotelRoomTypeId { get; set; }
        public Guid HotelDetailsId { get; set; }
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string BeddingName { get; set; } = default!;
        public string RoomTypeName { get; set; } = default!;
        public bool IsEnabled { get; set; }
        public bool IsExtraBed { get; set; }
        public bool IsShared { get; set; }
        public bool IsActive { get; set; }
        public int MaxAdultOccupancy { get; set; }
        public int MaxChildOccupancy { get; set; }
        public int RoomNumber { get; set; }
        public int AvailableRooms { get; set; }
        public List<InventoryConfigurationDto> InventoryConfiguration { get; set; }
        public List<InclusionsDto> Inclusions { get; set; }
    }

}
