using FluentValidation;

namespace hotelBooking.Application.Features.Users.Commands.CreateUserDetails
{
    public class CreateUserDetailsCommandValidator : AbstractValidator<CreateUserDetailsCommand>
    {
        /// <summary>
        /// Fluent Validation Implementation
        /// </summary>
        public CreateUserDetailsCommandValidator()
        {
            RuleFor(p => p.UserName)
                .NotEmpty().WithMessage("{UserName} is required.")
                .NotNull()
                .MaximumLength(50).WithMessage("{UserName} must not exceed 50 characters.");

            RuleFor(p => p.Email)
               .NotEmpty().WithMessage("{EmailAddress} is required.");

            RuleFor(p => p.FirstName)
                .NotEmpty().WithMessage("{FirstName} is required.");
                //.GreaterThan(0).WithMessage("{FirstName} should be greater than zero.");
        }
    }
}
