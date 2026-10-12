using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRates.Queries.GetRatePlanDetail.Model;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetRatePlanDetail
{
    public class GetRatePlanDetailQuery : IRequest<ResponseModel<RatePlanDetailModel>>
    {
        public Guid RatePlanId { get; set; }
    }
}
