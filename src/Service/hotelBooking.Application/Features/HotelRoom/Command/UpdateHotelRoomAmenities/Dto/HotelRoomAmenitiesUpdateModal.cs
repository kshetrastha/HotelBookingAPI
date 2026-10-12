using hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomAmenities.Dto;

namespace hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelRoomAmenities.Dto
{
    public class HotelRoomAmenitiesUpdateModal : HotelRoomAmenitiesCreateModal
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
