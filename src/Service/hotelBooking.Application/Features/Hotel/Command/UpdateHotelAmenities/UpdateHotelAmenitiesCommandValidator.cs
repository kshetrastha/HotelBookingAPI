using FluentValidation;

namespace hotelBooking.Application.Features.Hotel.Command.UpdateHotelAmenities
{
    public class UpdateHotelAmenitiesCommandValidator
    : AbstractValidator<UpdateHotelAmenitiesCommand>
    {
        public UpdateHotelAmenitiesCommandValidator()
        {
            //{
            //    RuleFor(p => p.Id)
            //        .NotEqual(new Guid())
            //        .NotEmpty().WithMessage("{Id} is required.")
            //        .NotNull();

            //    RuleFor(p => p.AmenitiesId)
            //        .NotEqual(new Guid())
            //        .NotEmpty().WithMessage("{Amenities} is required.");
                
            //    RuleFor(p => p.HotelDetailsId)
            //        .NotEqual(new Guid())
            //       .NotEmpty().WithMessage("{Hotel} is required.");

            //    RuleFor(p => p.Price)
            //        .GreaterThan(0).WithMessage("{Price} is required.")
            //        .When(p => p.IsPaid);
            //}
        }
    }
}
