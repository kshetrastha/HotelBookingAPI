using hotelBooking.Domain.Entities.Client.DatabaseModel;
using hotelBooking.Shared.Enumerations;
using ServiceRestriction.Domain.Entities.Coupon.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Coupon.DatabaseModel;

[Table("Detail", Schema = "Coupon")]
public class CouponDetail : EntityBase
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

    public virtual ICollection<CouponServiceRestriction>? CouponServiceRestriction { get; set; }
    public virtual ICollection<CouponClaimHistory>? CouponClaimHistory { get; set; }
}
