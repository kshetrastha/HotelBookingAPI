using hotelBooking.Domain.Entities;
using hotelBooking.Domain.Entities.Coupon.DatabaseModel;
using hotelBooking.Shared.Enumerations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceRestriction.Domain.Entities.Coupon.DatabaseModel;

[Table("ServiceRestriction", Schema = "Coupon")]
public class CouponServiceRestriction : EntityBase
{
    public Guid TargetId { get; set; }
    public TransactionForEnum TargetType { get; set; }

    [ForeignKey("CouponDetailId")]
    public CouponDetail CouponDetail { get; set; } = default!;
    public Guid CouponDetailId { get; set; }
}
