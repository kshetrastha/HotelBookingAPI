using FluentValidation;

namespace Application.Models.SuperAdmin.HotelRate.Surcharge.Validators
{
    public class SurchargeValidator : AbstractValidator<SurChargeCreateModel>
    {
        public SurchargeValidator()
        {
            RuleFor(p => p.Name)
                .NotEmpty().WithMessage("Name is required.");

            RuleFor(p => p.SelectedDays)
                .NotEmpty().WithMessage("Days is required.");

            RuleFor(p => p.ChargeFor)
                .NotEmpty().WithMessage("Select charge type.");

            RuleFor(p => p.HotelRoomTypeIds)
                .NotEmpty().WithMessage("Select room category type.");

            RuleFor(p => p.StartDate)
                .NotEmpty().WithMessage("Start date is required.")
                .GreaterThan(new DateOnly(DateTime.Now.Year - 1, 1, 1)).WithMessage($"Year {DateTime.Now.Year} is already ended.");

            RuleFor(p => p.EndDate)
                .NotEmpty().WithMessage("End date is required.")
                .GreaterThan(p => p.StartDate).WithMessage("Must be greater than start date.");
        }
    }
}
