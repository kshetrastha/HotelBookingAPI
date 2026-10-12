using FluentValidation;

namespace hotelBooking.Application.Features.Hotel.Command.CreateHotelContactPerson
{
    public class CreateHotelContactPersonValidator : AbstractValidator<CreateHotelContactPersonCommand>
    {
        public CreateHotelContactPersonValidator()
        {
            RuleFor(p => p.Name)
                .NotEmpty().WithMessage("{Name} is required.")
                .NotNull();

            RuleFor(p => p.ContactType)
            .NotEmpty().WithMessage("{ContactType} is required.");

            RuleFor(p => p.Phone)
                .NotEmpty().WithMessage("{Phone} is required.");

            RuleFor(p => p.Email)
                .NotEmpty().WithMessage("{Phone} is required.");

            RuleFor(p => p.HotelDetailsId)
                .NotEmpty().NotEqual(Guid.Empty).WithMessage("{HotelId} is required.");
        }

    }
}
