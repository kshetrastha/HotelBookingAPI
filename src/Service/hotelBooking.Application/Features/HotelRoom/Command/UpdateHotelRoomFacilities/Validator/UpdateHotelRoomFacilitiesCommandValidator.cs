using FluentValidation;

namespace hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelRoomFacilities.Validator
{

    public class UpdateHotelRoomFacilitiesCommandValidator : AbstractValidator<UpdateHotelRoomFacilitiesCommand>
    {
        public UpdateHotelRoomFacilitiesCommandValidator()
        {
            RuleForEach(x => x.FacilitiesList).SetValidator(new HotelRoomFacilitiesUpdateModalValidator());
        }
    }

}
