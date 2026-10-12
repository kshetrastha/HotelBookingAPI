using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRates.Queries.GetSurChargeList.Model;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetSurChargeList
{
    public class GetSurChargeListQuery : IRequest<ResponseModel<List<SurChargeDetailModel>>>
    {
        public Guid RatePlanId { get; set; }

    }
}
