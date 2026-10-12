using FluentValidation;

namespace hotelBooking.Application.Features.Hotel.Command.UpdateHotelAddress
{
    public class UpdateHotelAddressCommandValidator
: AbstractValidator<UpdateHotelAddressCommand>
    {
        public UpdateHotelAddressCommandValidator()
        {
            RuleFor(p => p.Id)
                .NotEqual(new Guid())
                .NotEmpty().WithMessage("{Id} is required.")
                .NotNull();

            RuleFor(p => p.StateId)
                .NotEqual(0)
                .NotEmpty().WithMessage("{State} is required.");

            RuleFor(p => p.CountryId)
                .NotEqual(0)
                .NotEmpty().WithMessage("{Country} is required.");

            RuleFor(p => p.HotelDetailsId)
                .NotEqual(new Guid())
                .NotEmpty().WithMessage("{Hotel} is required.");

            RuleFor(p => p.City)
                .NotEmpty().WithMessage("{City} is required.");
        }
    }
}
