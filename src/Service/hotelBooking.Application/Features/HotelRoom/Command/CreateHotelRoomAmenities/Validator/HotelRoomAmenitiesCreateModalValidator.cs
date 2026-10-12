using FluentValidation;
using hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomAmenities.Dto;

namespace hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomAmenities.Validator
{
    public class RoomAmenitiesModalValidator<T> : AbstractValidator<T> where T : HotelRoomAmenitiesCreateModal
    {
        public RoomAmenitiesModalValidator()
        {
            RuleFor(p => p.RoomAmenitiesId)
                .NotEqual(new Guid())
                .NotEmpty().WithMessage("{Parent Amenities} is required.")
                .NotNull();

        }
    }

    public class HotelRoomAmenitiesCreateModalValidator : RoomAmenitiesModalValidator<HotelRoomAmenitiesCreateModal>
    {
        public HotelRoomAmenitiesCreateModalValidator() { }
    }
}
