using Application.Interface.Common;
using FluentValidation;

namespace Application.Models.SuperAdmin.Hotel.SelfBooking.Validator
{
    public class CheckoutModelValidator : AbstractValidator<SelfBookingCheckoutModel>
    {
        public CheckoutModelValidator(IUtilitiesService utilities)
        {
            RuleFor(p => p.PaidAmount)
                .NotNull().WithMessage("Amount is required.")
                .GreaterThan(0).WithMessage("Amount is required."); 
            
            RuleFor(x => x.ContactPerson).SetValidator(new ContactPersonValidator(utilities));
        }
    }
}
