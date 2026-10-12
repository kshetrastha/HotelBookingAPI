namespace hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomAmenities.Dto
{
    public class HotelRoomAmenitiesCreateModal
    {
        public Guid HotelRoomTypeId { get; set; }
        public Guid RoomAmenitiesId { get; set; }
        public bool IsProvided { get; set; }
        public bool IsPaid { get; set; }
        public double? Price { get; set; }
    }
}
