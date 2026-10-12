using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Coupon.CouponDetail;

namespace Application.Interface.SuperAdmin.Coupon;

public interface ICouponDetailService : ITransientService
{
    Task<CouponPaginationModel> GetList(CouponPaginationModel model);
    Task<CouponDetailWithService> GetDetail(Guid Id);
    Task<ResponseModel<string>> Create(CouponDetailCreateModel model);
    Task<ResponseModel<string>> Update(CouponDetailUpdateModel model);
}
