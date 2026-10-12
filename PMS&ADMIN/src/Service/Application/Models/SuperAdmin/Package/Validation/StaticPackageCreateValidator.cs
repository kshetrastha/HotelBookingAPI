using FluentValidation;

namespace Application.Models.SuperAdmin.Package.Validation;

public class StaticPackageValidator<T> : AbstractValidator<T> where T : StaticPackageCreateModel
{
    public StaticPackageValidator()
    {
        RuleFor(p => p.Name).NotEmpty().WithMessage("Name is required.");
        RuleFor(p => p.Code).NotEmpty().WithMessage("Days is required.");
        
        RuleFor(p => p.Days).NotNull().WithMessage("Days is required.")
            .GreaterThan(0).WithMessage("Day cannot be 0.");
        RuleFor(p => p.Night).NotEmpty().WithMessage("Night is required.")
            .NotNull().WithMessage("Night is required.");

        RuleFor(p => p.MinAdt).NotEmpty().WithMessage("Min Adult is required.")
            .NotNull().WithMessage("Min Adult is required.");
        RuleFor(p => p.MaxAdt).NotEmpty().WithMessage("Max Adult is required.")
            .NotNull().WithMessage("Max Adult is required.");

        RuleFor(p => p.MaxChld).NotEmpty().WithMessage("Max Child is required.")
            .NotNull().WithMessage("Max Child is required.");

        RuleFor(x => x.StartDate).NotNull().WithMessage("Start Date is required.");
        RuleFor(x => x.EndDate).NotNull().WithMessage("End Date is required.")
            .GreaterThan(x => x.StartDate).WithMessage("End Date must be greater than Start Date.");

        RuleFor(x => x.SaleStartDate).NotNull().WithMessage("Sale Start Date is required.");
        RuleFor(x => x.SaleEndDate).NotNull().WithMessage("Sale End Date is required.")
            .GreaterThan(x => x.SaleStartDate).WithMessage("Sale End Date must be greater than Sale Start Date.");

        RuleFor(x => x.TravelStart).NotNull().WithMessage("Travel Start Date is required.");
        RuleFor(x => x.TravelEnd).NotNull().WithMessage("Travel End Date is required.")
            .GreaterThan(x => x.TravelStart).WithMessage("Travel End Date must be greater than Travel Start Date.");

    }
}

public class StaticPackageCreateValidator : StaticPackageValidator<StaticPackageCreateModel>
{
    public StaticPackageCreateValidator()
    {
    }
}

public class StaticPackageDtoValidator : StaticPackageValidator<StaticPackageDto>
{
    public StaticPackageDtoValidator()
    {
    }
}

