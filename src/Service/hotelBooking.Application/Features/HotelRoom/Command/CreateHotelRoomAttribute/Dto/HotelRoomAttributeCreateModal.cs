namespace hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomAttribute.Dto
{
    public class HotelRoomAttributeCreateModal
    {
        public Guid Id { get; set; } = Guid.Empty;
        public bool IsProvided { get; set; }
        public Guid RoomAttributeId { get; set; }
        public Guid BeddingRoomTypeMatrixId { get; set; }
    }
}
