using hotelBooking.Shared.Enumerations;

namespace hotelBooking.Domain.Entities.Coupon.DataTransferObjects;
public class CouponDetailCreateModel : CouponDetailBaseModel
{
    public List<Guid>? HotelIds { get; set; }
    public List<Guid>? PackageIds { get; set; }
}

public class CouponDetailBaseModel
{
    public string Code { get; set; }
    public string Description { get; set; }
    public decimal DiscountAmount { get; set; }
    public DiscountTypeEnum DiscountType { get; set; }
    public int MaximumUsageLimit { get; set; }
    public int PerUserLimit { get; set; }
    public int MinOrderAmount { get; set; }
    public int MaxOrderAmount { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public bool IsForAllPurhase { get; set; }
}