using FluentValidation;
using hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelRoomAmenities.Dto;

namespace hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelRoomAmenities.Validator
{
    public class UpdateHotelRoomAmenitiesCommandValidator : AbstractValidator<UpdateHotelRoomAmenitiesCommand>
    {
        public UpdateHotelRoomAmenitiesCommandValidator()
        {
            RuleForEach(x => x.AmenitiesList).SetValidator(new HotelRoomAmenitiesUpdateModalValidator());
        }
    }
}
