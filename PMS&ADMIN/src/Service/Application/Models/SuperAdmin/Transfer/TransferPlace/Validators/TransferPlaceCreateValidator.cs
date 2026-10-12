using FluentValidation;

namespace Application.Models.SuperAdmin.Transfer.TransferPlace.Validators;

public class TransferPlaceValidator<T> : AbstractValidator<T> where T : TransferPlaceCreateModel
{
    public TransferPlaceValidator()
    {
        RuleFor(p => p.Name)
            .NotEmpty().WithMessage("Name is required.")
            .NotNull().WithMessage("Name is required.");

        RuleFor(p => p.AlternativeName)
            .NotEmpty().WithMessage("Alternative Name is required.")
            .NotNull().WithMessage("Alternative Name is required.");

        RuleFor(p => p.CityId)
            .NotEmpty().WithMessage("City is required.")
            .NotNull().WithMessage("City is required.")
            .GreaterThan(0).WithMessage("City is required.");
    }
}

public class TransferPlaceCreateValidator : TransferPlaceValidator<TransferPlaceCreateModel>
{
    public TransferPlaceCreateValidator()
    {
    }
}


public class TransferPlaceUpdateValidator : TransferPlaceValidator<TransferPlaceUpdateModel>
{
    public TransferPlaceUpdateValidator()
    {
        RuleFor(p => p.Id)
            .NotEmpty().WithMessage("Id is required.")
            .NotNull().WithMessage("Id is required.");
    }
}