using FluentValidation;

namespace hotelBooking.Application.Features.Hotel.Command.UpdateHotelDetail
{

    public class UpdateHotelDetailCommandValidator
: AbstractValidator<UpdateHotelDetailCommand>
    {
        public UpdateHotelDetailCommandValidator()
        {
            RuleFor(p => p.Id)
                .NotEmpty().WithMessage("{Id} is required.")
                .NotEqual(Guid.Empty);

            RuleFor(p => p.Name)
                .NotEmpty().WithMessage("{Name} is required.")
                .NotNull();

            RuleFor(p => p.Telephone)
               .NotEmpty().WithMessage("{Telephone} is required.");

            RuleFor(p => p.EstablishedYear)
                .NotEmpty().WithMessage("{Established Year} is required.");
        }
    }

}
