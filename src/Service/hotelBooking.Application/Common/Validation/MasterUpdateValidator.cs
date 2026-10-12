using FluentValidation;
using hotelBooking.Domain.Common;

namespace hotelBooking.Application.Common.Validation
{
    public class MasterUpdateValidator<T> : AbstractValidator<T> where T : MasterUpdateModel
    {
        public MasterUpdateValidator()
        {
            RuleFor(x => x.Id)
              .NotEmpty()
              .NotNull().NotEqual(new Guid())
              .WithMessage("Id is required");

            RuleFor(x => x.Name)
              .NotEmpty()
              .WithMessage("Name is required");
        }
    }
}
