using Application.Models.SuperAdmin.Hotel.HotelFacilities.Validators;
using FluentValidation;

namespace Application.Models.SuperAdmin.Destination.PopularDestination.Validators
{
    public class PopularDestinationValidator : AbstractValidator<PopularDestinationDto>
    {
        public PopularDestinationValidator()
        {
            RuleFor(p => p.CountryId).GreaterThan(0).WithMessage("Country is required.");
            RuleFor(p => p.StateId).GreaterThan(0).WithMessage("State is required.");
            RuleFor(p => p.TimeZone).NotEmpty().WithMessage("Time Zone is required.");
            RuleFor(p => p.Currency).NotEmpty().WithMessage("Currency is required.");
            RuleFor(p => p.Description).NotEmpty().WithMessage("Description is required.");
            RuleFor(p => p.Visiting).NotEmpty().WithMessage("Visiting is required.");
            RuleFor(p => p.CulturalExp).NotEmpty().WithMessage("Cultural Exp is required.");
            RuleFor(p => p.Tips).NotEmpty().WithMessage("Tips is required.");
            RuleFor(p => p.GettingThere).NotEmpty().WithMessage("GettingThere is required.");
            RuleForEach(x => x.LocalWeather).SetValidator(new LocalWeatherValidator());
        }
    }

    public class LocalWeatherValidator : AbstractValidator<LocalWeatherDto>
    {
        public LocalWeatherValidator()
        {
            RuleFor(p => p.StartTemp).NotNull().When(x => x.StartMonth > 0).WithMessage("Country is required.");
            RuleFor(p => p.EndTemp).NotNull().When(x => x.EndMonth > 0).WithMessage("Country is required.");
        }
    }
}
