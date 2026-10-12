using hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomFacilities.Dto;

namespace hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelRoomFacilities.Dto
{
    public class HotelRoomFacilitiesUpdateModal : HotelRoomFacilitiesCreateModal
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
