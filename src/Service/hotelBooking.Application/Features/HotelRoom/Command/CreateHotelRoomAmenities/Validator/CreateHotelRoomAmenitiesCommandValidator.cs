using FluentValidation;

namespace hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomAmenities.Validator
{
    public class CreateHotelRoomAmenitiesCommandValidator : AbstractValidator<CreateHotelRoomAmenitiesCommand>
    {
        public CreateHotelRoomAmenitiesCommandValidator()
        {
            RuleForEach(x => x.RoomAmenitiesList).SetValidator(new HotelRoomAmenitiesCreateModalValidator());
        }
    }
}
