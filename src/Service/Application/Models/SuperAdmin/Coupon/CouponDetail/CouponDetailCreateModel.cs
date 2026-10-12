using Application.Models.SuperAdmin.Hotel.Common;

namespace Application.Models.SuperAdmin.Coupon.CouponDetail;

public class CouponDetailCreateModel : CouponDetailBaseModel
{
    public List<Guid>? HotelIds { get; set; }
    public List<Guid>? PackageIds { get; set; }

    public List<HotelDropdownModel> HotelList { get; set; }
}

public class CouponDetailUpdateModel : CouponDetailCreateModel
{
    public Guid Id { get; set; }
    public bool IsActive { get; set; }
}

public class CouponDetailBaseModel
{
    public string Code { get; set; }
    public string Description { get; set; }
    public decimal DiscountAmount { get; set; }
    public int DiscountType { get; set; }
    public int MaximumUsageLimit { get; set; }
    public int PerUserLimit { get; set; }
    public int MinOrderAmount { get; set; }
    public int MaxOrderAmount { get; set; }
    public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    public DateOnly EndDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);

    public bool IsForAllPurhase { get; set; } = true;
}