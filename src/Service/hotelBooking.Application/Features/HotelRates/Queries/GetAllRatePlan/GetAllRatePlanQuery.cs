using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRates.Queries.GetAllRatePlan.Dto;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetAllRatePlan
{
    public class GetAllRatePlanQuery : IRequest<ResponseModel<List<RatePlanListModel>>>
    {
        public Guid HotelDetailsId { get; set; }
    }
}
