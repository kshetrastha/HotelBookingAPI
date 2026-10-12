using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Coupon.DataTransferObjects;

namespace hotelBooking.Application.Features.Coupon.Queries.CouponDetailList.Dto;
public class CouponDetailPaginationDto : PaginationModel
{
    public CouponDetailPaginationDto(PaginationSetting setting)
    {
        PaginationSetting = setting;
        DataList = new List<CouponDetailDto>();
    }
    public List<CouponDetailDto> DataList { get; set; }
}
