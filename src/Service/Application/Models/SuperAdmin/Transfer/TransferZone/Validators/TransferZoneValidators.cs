using FluentValidation;

namespace Application.Models.SuperAdmin.Transfer.TransferZone.Validators;

public class TransferZoneValidators<T> : AbstractValidator<T> where T : TransferZoneCreateModel
{
    public TransferZoneValidators()
    {
        RuleFor(p => p.Name)
            .NotEmpty().WithMessage("Name is required.")
            .NotNull().WithMessage("Name is required.");

        RuleFor(p => p.CityId)
            .NotEmpty().WithMessage("City is required.")
            .NotNull().WithMessage("City is required.")
            .GreaterThan(0).WithMessage("City is required.");

        RuleFor(p => p.Places)
            .NotEmpty().WithMessage("Select at least one place.")
            .NotNull().WithMessage("Select at least one place.");
    }
}

public class TransferPlaceCreateValidator : TransferZoneValidators<TransferZoneCreateModel>
{
    public TransferPlaceCreateValidator()
    {
    }
}

public class TransferZoneUpdateValidator : TransferZoneValidators<TransferZoneUpdateModel>
{
    public TransferZoneUpdateValidator()
    {
        RuleFor(p => p.Id)
            .NotEmpty().WithMessage("Id is required.")
            .NotNull().WithMessage("Id is required.");
    }
}