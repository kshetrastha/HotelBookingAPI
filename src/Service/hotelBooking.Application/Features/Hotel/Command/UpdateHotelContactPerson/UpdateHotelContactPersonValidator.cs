using FluentValidation;

namespace hotelBooking.Application.Features.Hotel.Command.UpdateHotelContactPerson
{
    public class UpdateHotelContactPersonValidator : AbstractValidator<UpdateHotelContactPersonCommand>
    {
        public UpdateHotelContactPersonValidator()
        {
            RuleFor(c => c.Id)
                .NotNull().NotEmpty().
                NotEqual(Guid.Empty).WithMessage("{Id} is required.");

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
                .NotEmpty().WithMessage("{HotelId} is required.");
        }
    }
}
