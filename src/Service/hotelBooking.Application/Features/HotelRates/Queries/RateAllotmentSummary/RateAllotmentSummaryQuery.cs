using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRates.Queries.RateAllotmentSummary.Model;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.RateAllotmentSummary
{
    public class RateAllotmentSummaryQuery : IRequest<ResponseModel<List<RateAllotmentSummaryModel>>>
    {
        public Guid RatePlanId { get; set; }
        public Guid RoomTypeId { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
    }
}
