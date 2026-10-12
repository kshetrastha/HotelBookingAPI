using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.RoomRates.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetHotelRestriction
{
    public class GetHotelRestrictionQuery : IRequest<ResponseModel<List<HotelRestrictionDetailModel>>>
    {
        public Guid RatePlanId { get; set; }
    }
}
