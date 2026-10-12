namespace Application.Models.SuperAdmin.HotelRate.Allotment
{
    public class InventoryDtoForAllotment
    {
        public Guid Id { get; set; }
        public Guid BeddingRoomTypeMatrixId { get; set; }
        public string Name { get; set; } = default!;
        public string RoomTypeName { get; set; } = default!;
        public bool? AllotmentType { get; set; }
        public int CutOffDays { get; set; }
        public bool? OnRequest { get; set; }
        public int Allotments { get; set; }
        public bool? IsExtraBedAvailable { get; set; }

    }
}
