using hotelBooking.Domain.Entities.Booking.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Coupon.DatabaseModel;

[Table("ClaimHistory ", Schema = "Coupon")]
public class CouponClaimHistory : EntityBase
{
    public Guid AspNetUserId { get; set; }

    [ForeignKey("BookingDetailId")]
    public BookingDetail BookingDetail { get; set; } = default!;
    public Guid BookingDetailId { get; set; }

    [ForeignKey("CouponDetailId")]
    public CouponDetail CouponDetail { get; set; } = default!;
    public Guid CouponDetailId { get; set; }
}
