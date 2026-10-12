namespace hotelBooking.Application.Features.HotelRoom.Queries.GetInventoryListForRate.Dto
{
    public class InventoryDtoForRate
    {
        public Guid Id { get; set; }
        public Guid BeddingRoomTypeMatrixId { get; set; }
        public string Name { get; set; } = default!;
        public string RoomTypeName { get; set; } = default!;
        public string BeddingTypeName { get; set; } = default!;
    }
}
