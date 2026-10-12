using hotelBooking.Shared.Enumerations;

namespace hotelBooking.Domain.Entities.Coupon.DataTransferObjects;
public class CouponServiceRestrictionDto
{
    public Guid CouponDetailId { get; set; }
    public Guid TargetId { get; set; }
    public TransactionForEnum TargetType { get; set; }
}
