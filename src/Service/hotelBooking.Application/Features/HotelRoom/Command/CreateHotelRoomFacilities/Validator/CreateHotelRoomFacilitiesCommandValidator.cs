using FluentValidation;

namespace hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomFacilities.Validator
{
    public class CreateHotelRoomFacilitiesCommandValidator : AbstractValidator<CreateHotelRoomFacilitiesCommand>
    {
        public CreateHotelRoomFacilitiesCommandValidator()
        {
            RuleForEach(x => x.RoomFacilitiesList).SetValidator(new HotelRoomFacilitiesCreateModalValidator());
        }
    }
}
