using FluentValidation;

namespace hotelBooking.Application.Features.Hotel.Command.CreateHotelAmenities
{
    public class CreateHotelAmenitiesValidator : AbstractValidator<CreateHotelAmenitiesCommand>
    {
        public CreateHotelAmenitiesValidator()
        {
            RuleFor(p => p.HotelDetailsId)
                .NotEqual(new Guid())
               .NotEmpty().WithMessage("{Hotel} is required.");            
            
            RuleFor(p => p.AmenitiesId)
                .NotEqual(new Guid())
               .NotEmpty().WithMessage("{Amenities} is required.");

            RuleFor(p => p.Price)
                .GreaterThan(0)
                .NotEmpty().WithMessage("{Price} is required.")
                .When(p=> p.IsPaid);
        }
    }
}
