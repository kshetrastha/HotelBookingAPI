using FluentValidation;
using hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomAmenities.Validator;
using hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelRoomAmenities.Dto;

namespace hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelRoomAmenities.Validator
{
    public class HotelRoomAmenitiesUpdateModalValidator : RoomAmenitiesModalValidator<HotelRoomAmenitiesUpdateModal>
    {
        public HotelRoomAmenitiesUpdateModalValidator()
        {
        }
    }
}
