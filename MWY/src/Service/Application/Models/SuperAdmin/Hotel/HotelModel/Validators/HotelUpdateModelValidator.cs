using FluentValidation;

namespace Application.Models.SuperAdmin.Hotel.HotelModel.Validators
{
    public class HotelUpdateModelValidator : AbstractValidator<HotelUpdateModel>
    {
        public HotelUpdateModelValidator()
        {
            RuleFor(p => p.Name)
                    .NotNull().WithMessage("Hotel Name is required.")
                    .NotEmpty().WithMessage("Hotel Name is required.");

            RuleFor(p => p.Telephone)
                    .NotNull().WithMessage("Telephone is required.")
                   .NotEmpty().WithMessage("Telephone is required.");

            RuleFor(p => p.EstablishedYear)
                    .NotNull().WithMessage("Established Year is required.")
                    .NotEmpty().WithMessage("Established Year is required.")
                    .InclusiveBetween(1880, DateTime.Now.Year).WithMessage("Invalid established year");

            RuleFor(p => p.LastRenovationDate)
                    .GreaterThanOrEqualTo(p => p.EstablishedYear).When(p => p.LastRenovationDate.HasValue).WithMessage("Must be greater than Established year")
                    .LessThanOrEqualTo(DateTime.Now.Year).When(p => p.LastRenovationDate.HasValue).WithMessage("Cannot be greater than Current year");

            RuleFor(p => p.Star)
                    .NotNull().WithMessage("Rating is required.")
                    .NotEmpty().WithMessage("Rating is required.");
        }
    }
}
