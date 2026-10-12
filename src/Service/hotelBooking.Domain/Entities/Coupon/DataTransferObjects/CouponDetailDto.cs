namespace hotelBooking.Domain.Entities.Coupon.DataTransferObjects;


public class CouponDetailDto : CouponDetailBaseModel
{
    public Guid Id { get; set; }
    public bool IsActive { get; set; }
}


public class CouponDetailWithService : CouponDetailDto
{
    public List<CouponServiceRestrictionDto>? CouponServiceRestriction { get; set; }
}

