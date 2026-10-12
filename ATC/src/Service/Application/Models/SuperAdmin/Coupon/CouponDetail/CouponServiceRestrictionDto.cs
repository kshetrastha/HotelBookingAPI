using Application.Enum;

namespace Application.Models.SuperAdmin.Coupon.CouponDetail;

public class CouponServiceRestrictionDto
{
    public Guid CouponDetailId { get; set; }
    public Guid TargetId { get; set; }
    public TransactionForEnum TargetType { get; set; }
}
