namespace Application.Models.SuperAdmin.Coupon.CouponDetail;

public class CouponDetailDto : CouponDetailCreateModel
{
    public Guid Id { get; set; }
    public bool IsActive { get; set; }
    
    public string ActiveClass
    {
        get
        {
            return IsActive ? "success" : "danger";
        }
    }
    public string ActiveText
    {
        get
        {
            return IsActive ? "Active" : "Inactive";
        }
    }
}

public class CouponDetailWithService : CouponDetailUpdateModel
{
    public List<CouponServiceRestrictionDto>? CouponServiceRestriction { get; set; }
}
