namespace hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomFacilities.Dto
{
    public class HotelRoomFacilitiesCreateModal
    {
        public Guid HotelRoomTypeId { get; set; }
        public Guid RoomFacilitiesId { get; set; }
        public bool IsProvided { get; set; }
        public bool IsPaid { get; set; }
        public double? Price { get; set; }
    }
}
