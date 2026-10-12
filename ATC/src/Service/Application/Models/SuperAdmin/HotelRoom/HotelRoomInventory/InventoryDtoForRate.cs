namespace Application.Models.SuperAdmin.HotelRoom.HotelRoomInventory
{
    public class InventoryDtoForRate
    {
        public Guid Id { get; set; }
        public Guid BeddingRoomTypeMatrixId { get; set; }
        public string Name { get; set; } = default!;
        public string RoomTypeName { get; set; } = default!;
        public decimal? Amount { get; set; }
        public decimal? Markup { get; set; }
        public bool IsMarkupPercentage { get; set; }
        public string BeddingTypeName { get; set; } = default!;

    }

    public class InventoryModelToBind
    {
        public List<InventoryDtoForRate> RateList { get; set; }
        
    }
}
