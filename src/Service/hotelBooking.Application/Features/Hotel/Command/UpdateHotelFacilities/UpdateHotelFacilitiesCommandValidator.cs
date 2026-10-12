using FluentValidation;

namespace hotelBooking.Application.Features.Hotel.Command.UpdateHotelFacilities
{
    public class UpdateHotelFacilitiesModelValidator : AbstractValidator<UpdateHotelFacilitiesModel>
    {
        public UpdateHotelFacilitiesModelValidator()
        {
            RuleFor(p => p.FacilitiesId)
                .NotEqual(new Guid())
                .NotEmpty().WithMessage("{Amenities} is required.");

            RuleFor(p => p.HotelDetailsId)
                .NotEqual(new Guid())
               .NotEmpty().WithMessage("{Hotel} is required.");
        }
    }
}
