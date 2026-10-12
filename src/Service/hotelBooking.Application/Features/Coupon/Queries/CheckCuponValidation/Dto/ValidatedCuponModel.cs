using hotelBooking.Shared.Enumerations;

namespace hotelBooking.Application.Features.Coupon.Queries.CheckCuponValidation.Dto;
public class ValidatedCuponModel
{
    public decimal DiscountAmount { get; set; }
    public DiscountTypeEnum DiscountType { get; set; }
}
