using FluentValidation;
using hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomFacilities.Dto;

namespace hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomFacilities.Validator
{
    public class RoomFacilitiesModalValidator<T> : AbstractValidator<T> where T : HotelRoomFacilitiesCreateModal
    {
        public RoomFacilitiesModalValidator()
        {
            RuleFor(p => p.RoomFacilitiesId)
                .NotEqual(new Guid())
                .NotEmpty().WithMessage("{Parent Facility} is required.")
                .NotNull();
        }
    }

    public class HotelRoomFacilitiesCreateModalValidator : RoomFacilitiesModalValidator<HotelRoomFacilitiesCreateModal>
    {
        public HotelRoomFacilitiesCreateModalValidator()
        {

        }
    }
}
