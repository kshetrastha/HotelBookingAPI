using Application.Models.SuperAdmin.Destination.PopularDestination.Validators;
using FluentValidation;

namespace Application.Models.SuperAdmin.Transfer.TransferPrice.Validators;

public class TransferPriceValidators<T> : AbstractValidator<T> where T : TransferDetailPriceCreateModel
{
    public TransferPriceValidators()
    {
        RuleFor(p => p.Title)
            .NotEmpty().WithMessage("Title is required.")
            .NotNull().WithMessage("Title is required.");

        RuleFor(x => x.SaleStartDate).NotNull().WithMessage("Sale Start Date is required.");
        RuleFor(x => x.SaleEndDate).NotNull().WithMessage("Sale End Date is required.")
            .GreaterThan(x => x.SaleStartDate).WithMessage("Sale End Date must be greater than Sale Start Date.");

        RuleFor(x => x.TravelStart).NotNull().WithMessage("Travel Start Date is required.");
        RuleFor(x => x.TravelEnd).NotNull().WithMessage("Travel End Date is required.")
            .GreaterThan(x => x.TravelStart).WithMessage("Travel End Date must be greater than Travel Start Date.");
        RuleForEach(x => x.TransferPriceRange).SetValidator(new TransferPriceRangeModelValidator());
    }
}

public class TransferPriceCreateModelValidator : TransferPriceValidators<TransferDetailPriceCreateModel>
{
}

public class TransferPriceDetailValidator : TransferPriceValidators<TransferPriceDetailDto>
{

}

public class TransferPriceRangeModelValidator : AbstractValidator<TransferPriceRangeModel>
{
    public TransferPriceRangeModelValidator()
    {
        RuleFor(p => p.MinRange).NotEmpty().WithMessage("Range is required.").NotNull().WithMessage("Range is required.");
        RuleFor(p => p.MaxRange).NotEmpty().WithMessage("Range is required.").NotNull().WithMessage("Range is required.")
            .GreaterThanOrEqualTo(x => x.MinRange).WithMessage("Must be small to big or of equal range.");
    }
}