using FluentValidation;
using System.Reflection;

namespace Application.Models.SuperAdmin.GlobalSetting.PaymentConfig.Validation
{
    public class PaymentConfigValidator<T> : AbstractValidator<T> where T : PaymentConfigCreateModel
    {
        public PaymentConfigValidator()
        {
            RuleFor(x => x.EBankCodeId)
                .NotEmpty().WithMessage("EBank is required.")
                .NotEqual(new Guid()).WithMessage("EBank is required.");
            RuleFor(x => x.HotelDetailsId)
                .NotEmpty().WithMessage("Hotel is required.")
                .NotEqual(new Guid()).WithMessage("Hotel is required.");

            RuleFor(p => p.Name)
                .NotNull().WithMessage("Name is required.")
                .NotEmpty().WithMessage("Name is required.");
            RuleFor(p => p.Email)
                .NotNull().WithMessage("Email is required.")
                .NotEmpty().WithMessage("Email is required.");
            RuleFor(p => p.AccountNumber)
                .NotNull().WithMessage("Account Number is required.")
                .NotEmpty().WithMessage("Account Number is required.");
        }
    }

    public class PaymentConfigCreateValidator : PaymentConfigValidator<PaymentConfigCreateModel>
    {
        public PaymentConfigCreateValidator()
        {
        }
    }

    public class PaymentConfigUpdateValidator : PaymentConfigValidator<PaymentConfigUpdateModel>
    {
        public PaymentConfigUpdateValidator()
        {
        }
    }
}
