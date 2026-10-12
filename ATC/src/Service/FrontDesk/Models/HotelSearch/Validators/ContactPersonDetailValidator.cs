using FluentValidation;
using FrontDesk.Interface.Common;

namespace FrontDesk.Models.HotelSearch.Validators;

public class ContactPersonDetailValidator : AbstractValidator<ContactPersonDetailDto>
{
    public ContactPersonDetailValidator(IUtilitiesService utilities)
    {
        RuleFor(x => x.FullName)
            .NotEmpty()
            .WithMessage("Name is required.");
         RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email is required.")
            .EmailAddress()
            .WithMessage("Invalid email format.");
        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .WithMessage("Phone Number is required.")
            .Matches(@"^\d{10}$")
            .WithMessage("Phone Number must be 10 digits.");
        RuleFor(x => x.AddressLine1)
            .NotEmpty()
            .WithMessage("Address Line 1 is required.");
        RuleFor(x => x.Country)
            .NotEmpty()
            .WithMessage("Country is required.");
        RuleFor(x => x.State)
            .NotEmpty()
            .WithMessage("State is required.");
        RuleFor(x => x.City)
            .NotEmpty()
            .WithMessage("City is required.");
        RuleFor(x => x.ZipCode)
            .NotEmpty()
            .WithMessage("Zip Code is required.")
            .Matches(@"^\d{5}$")
            .WithMessage("Zip Code must be 5 digits.");

        //RuleForEach(x => x.DocumentList).SetValidator(new DocumentListModelvalidator(utilities));

    }
    public class DocumentListModelvalidator : AbstractValidator<DocumentListModel>
    {
        public DocumentListModelvalidator(IUtilitiesService utilities)
        {
            RuleFor(p => p.IdNo)
                .NotNull().WithMessage("Id Number is required.").When(p => p.Type > 0)
                .NotEmpty().WithMessage("Id Number is required.").When(p => p.Type > 0);


            RuleFor(p => p.FrontFile)
                .NotNull().WithMessage("Front file is required.")
                .When(p => p.Type > 0);

            RuleFor(p => p.BackFile)
                .NotNull().WithMessage("Back file is required.")
                .When(p => p.Type > 0  && utilities.CheckBackRequiredDocument(p.Type));
        }
    }
}
