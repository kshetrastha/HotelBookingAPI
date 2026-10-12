using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.RoomRates.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetMarketRestriction
{
    public class GetMarketRestrictionQuery : IRequest<ResponseModel<List<MarketRestrictionDto>>>
    {
        public Guid RatePlanId { get; set; }
    }
}
