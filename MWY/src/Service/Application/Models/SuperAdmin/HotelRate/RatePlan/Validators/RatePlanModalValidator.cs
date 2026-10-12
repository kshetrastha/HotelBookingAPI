using FluentValidation;

namespace Application.Models.SuperAdmin.HotelRate.RatePlan.Validators
{
    public class RatePlanModalValidator : AbstractValidator<RatePlanModal>
    {
        public RatePlanModalValidator()
        {

            RuleFor(p => p.Name)
                .NotEmpty().WithMessage("Name is required.");


            RuleFor(p => p.Code)
                .NotEmpty().WithMessage("Code is required.");

            RuleFor(p => p.StartDate)
                .NotEmpty().WithMessage("Start date is required.")
                .GreaterThan(new DateOnly(DateTime.Now.Year-1, 1, 1)).WithMessage($"Year {DateTime.Now.Year} is already ended.");

            RuleFor(p => p.EndDate)
                .NotEmpty().WithMessage("End date is required.")
                .GreaterThan(p => p.StartDate).WithMessage("Must be greater than start date."); ;
        }
    }
}
