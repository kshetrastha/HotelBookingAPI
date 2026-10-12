using FluentValidation;
using hotelBooking.Domain.Common;

namespace hotelBooking.Application.Common.Validation
{
    public class MasterCreateValidator<T> : AbstractValidator<T> where T :MasterCreateModel
    {
        public MasterCreateValidator()
        {
            RuleFor(x => x.Name)
              .NotEmpty()
              .WithMessage("Name is required");
        }
    }
}
