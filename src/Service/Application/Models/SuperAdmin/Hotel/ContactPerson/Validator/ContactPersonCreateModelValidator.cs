using Application.ServiceExtension.FluentValidation;
using FluentValidation;
using System.Text.RegularExpressions;

namespace Application.Models.SuperAdmin.Hotel.ContactPerson.Validator
{
    public class ContactPersonValidator<T> : AbstractValidator<T> where T : ContactPersonCreateModel
    {
        public ContactPersonValidator()
        {
            RuleFor(p => p.Name)
                .NotEmpty().WithMessage("Name is required.")
                .NotNull().WithMessage("Name is required.");

            RuleFor(p => p.ContactType)
                .NotEmpty().WithMessage("Select contact type.");

            RuleFor(p => p.Phone)
                .NotEmpty().WithMessage("Phone is required.")
                .MatchPhoneNumberRule().WithMessage("Invalid phone number.");;

            RuleFor(p => p.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("A valid email is required"); ;
        }
    }
    public class ContactPersonCreateModelValidator : ContactPersonValidator<ContactPersonCreateModel> 
    {
        public ContactPersonCreateModelValidator()
        {
        }
    }
}
