using FluentValidation;

namespace hotelBooking.Application.Features.Hotel.Command.CreateHotelDetail
{
    public class CreateHotelDetailCommandValidator
        : AbstractValidator<CreateHotelDetailCommand>
    {
        public CreateHotelDetailCommandValidator()
        {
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
