using FluentValidation;

namespace Application.Models.SuperAdmin.Transfer.TransferDetail.Validators;

public class TransferDetailValidators<T> : AbstractValidator<T> where T : TransferDetailCreateModel
{
    public TransferDetailValidators()
    {
        RuleFor(p => p.Name).NotEmpty().WithMessage("Name is required.");
        RuleFor(p => p.Code).NotEmpty().WithMessage("Days is required.");

        RuleFor(p => p.ProductCategoryId).NotEmpty().WithMessage("Category is required.");
        RuleFor(p => p.ProductSubCategoryId).NotEmpty().WithMessage("Sub-Category is required.");

        RuleFor(p => p.CityToId).NotNull().WithMessage("City From is required.")
            .GreaterThan(0).WithMessage("City To is required.");
        RuleFor(p => p.CityFromId).NotNull().WithMessage("City From is required.")
            .GreaterThan(0).WithMessage("City From is required.");

        RuleFor(p => p.CutOffDuration).NotEmpty().WithMessage("Cutoff Duration is required.")
            .NotNull().WithMessage("Cutoff Duration is required.");
        RuleFor(p => p.DurationType).NotEmpty().WithMessage("Duration is required.")
            .NotNull().WithMessage("Duration is required.");

        RuleFor(p => p.ZoneFromIds).NotEmpty().WithMessage("Zone From is required.");
        RuleFor(p => p.ZoneToIds).NotEmpty().WithMessage("Zone To is required.");
        RuleFor(p => p.VehicleTypeIds).NotEmpty().WithMessage("Vehicle is required.");

        RuleFor(p => p.MinAdt).NotEmpty().WithMessage("Min Adult is required.")
            .NotNull().WithMessage("Min Adult is required.");
        RuleFor(p => p.MaxAdt).NotEmpty().WithMessage("Max Adult is required.")
            .NotNull().WithMessage("Max Adult is required.");

        RuleFor(p => p.MaxChld).NotEmpty().WithMessage("Max Child is required.")
            .NotNull().WithMessage("Max Child is required.");

        RuleFor(x => x.OperationFrom).NotNull().WithMessage("Operation from is required.");
        RuleFor(x => x.OperationTo).NotNull().WithMessage("Operation To is required.");
        
        RuleFor(x => x.SaleStartDate).NotNull().WithMessage("Sale Start Date is required.");
        RuleFor(x => x.SaleEndDate).NotNull().WithMessage("Sale End Date is required.")
            .GreaterThan(x => x.SaleStartDate).WithMessage("Sale End Date must be greater than Sale Start Date.");

        RuleFor(x => x.TravelStart).NotNull().WithMessage("Travel Start Date is required.");
        RuleFor(x => x.TravelEnd).NotNull().WithMessage("Travel End Date is required.")
            .GreaterThan(x => x.TravelStart).WithMessage("Travel End Date must be greater than Travel Start Date.");
    }
}

public class TransferDetailCreateModelValidator : TransferDetailValidators<TransferDetailCreateModel>
{

}

public class TransferDetailUpdateModelValidator : TransferDetailValidators<TransferDetailUpdateModel>
{

}