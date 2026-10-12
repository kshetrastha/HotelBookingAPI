using Application.Interface.Common;
using FluentValidation;

namespace Application.Models.SuperAdmin.Hotel.SelfBooking.Validator
{
    public class ContactPersonValidator : AbstractValidator<ContactPersonDetailModel>
    {
        public ContactPersonValidator(IUtilitiesService utilities)
        {
            RuleFor(p => p.FullName)
                .NotNull().WithMessage("Full Name is required.")
                .NotEmpty().WithMessage("Full Name is required.");            
            
            RuleFor(p => p.PhoneNumber)
                .NotNull().WithMessage("Phone Number is required.")
                .NotEmpty().WithMessage("Phone Number is required.");            
            
            RuleFor(p => p.AddressLine1)
                .NotNull().WithMessage("Address Line 1 is required.")
                .NotEmpty().WithMessage("Address Line 1 is required.");           
            
            RuleFor(p => p.State)
                .NotNull().WithMessage("State is required.")
                .NotEmpty().WithMessage("State is required.");            
            
            RuleFor(p => p.ZipCode)
                .NotNull().WithMessage("ZipCode is required.")
                .NotEmpty().WithMessage("ZipCode is required.");

            RuleFor(p => p.Email)
                .NotNull().WithMessage("Email is required.")
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid Email");

            RuleForEach(x => x.DocumentList).SetValidator(new DocumentListModelvalidator(utilities));
        }
    }

    public class DocumentListModelvalidator : AbstractValidator<DocumentListModel>
    {
        public DocumentListModelvalidator(IUtilitiesService utilities)
        {
            RuleFor(p => p.IdNo)
                .NotNull().WithMessage("Id Number is required.")
                .NotEmpty().WithMessage("Id Number is required.");

            RuleFor(p => p.FrontFile)
                .NotNull()
                .WithMessage("Front file is required.");

            RuleFor(p => p.BackFile)
                .NotNull()
                .When(p => utilities.CheckBackRequiredDocument(p.Type))
                .WithMessage("Back file is required.");
        }
    }
}
