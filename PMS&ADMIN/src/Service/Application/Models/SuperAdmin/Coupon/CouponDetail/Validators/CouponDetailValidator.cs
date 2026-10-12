using FluentValidation;

namespace Application.Models.SuperAdmin.Coupon.CouponDetail.Validators;

public class CouponDetailValidator<T> : AbstractValidator<T> where T : CouponDetailBaseModel
{
    public CouponDetailValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Coupon code is required.")
            .NotNull().WithMessage("Coupon code is required.");
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .NotNull().WithMessage("Description is required.");

        RuleFor(x => x.DiscountAmount)
            .NotEmpty().WithMessage("Amount is required.")
            .NotNull().WithMessage("Amount is required.")
            .GreaterThan(0).WithMessage("Amount must be greater than 0.");

        RuleFor(x => x.MaximumUsageLimit)
            .NotEmpty().WithMessage("Usage limit is required.")
            .NotNull().WithMessage("Usage limit is required.")
            .GreaterThan(0).WithMessage("Usage limit must be greater than 0.");

        RuleFor(x => x.PerUserLimit)
            .NotEmpty().WithMessage("Per user limit is required.")
            .NotNull().WithMessage("Per user limit is required.")
            .GreaterThan(0).WithMessage("Per user limit must be greater than 0.");

        RuleFor(x => x.MinOrderAmount)
            .NotEmpty().WithMessage("Min Order Amount is required.")
            .NotNull().WithMessage("Min Order Amount is required.");

        RuleFor(x => x.MaxOrderAmount)
            .NotEmpty().WithMessage("Max Amount is required.")
            .NotNull().WithMessage("Max Amount is required.");

        RuleFor(x => x.StartDate).NotNull().WithMessage("Start Date is required.");
        RuleFor(x => x.EndDate).NotNull().WithMessage("End Date is required.")
            .GreaterThan(x => x.StartDate).WithMessage("End Date must be greater than Start Date.");

    }
}


public class CouponDetailCreateModelValidator : CouponDetailValidator<CouponDetailCreateModel> { }
public class CouponDetailUpdateModelValidator : CouponDetailValidator<CouponDetailUpdateModel> {
    public CouponDetailUpdateModelValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
    }
}