using FluentValidation;

namespace hotelBooking.Application.Features.Hotel.Command.CreateHotelFacilities
{
    public class CreateHotelFacilitiesCommandValidator : AbstractValidator<CreateHotelFacilitiesCommand>
    {
        public CreateHotelFacilitiesCommandValidator()
        {
        }
    }

    public class HotelFacilitiesCreateModalValidator : AbstractValidator<HotelFacilitiesCreateModal>
    {
        public HotelFacilitiesCreateModalValidator()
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
