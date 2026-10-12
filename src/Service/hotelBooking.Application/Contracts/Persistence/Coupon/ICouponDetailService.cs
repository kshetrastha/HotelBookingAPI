using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Coupon.Queries.CouponDetailList;
using hotelBooking.Application.Features.Coupon.Queries.CouponDetailList.Dto;
using hotelBooking.Domain.Entities.Coupon.DatabaseModel;

namespace hotelBooking.Application.Contracts.Persistence.Coupon;
public interface ICouponDetailService : IRepositoryBase<CouponDetail>
{
    Task<CouponDetail> GetById(Guid id);
    Task<CouponDetailPaginationDto> GetList(CouponDetailListQuery request);
}
