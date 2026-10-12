using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.RoomRates.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetChargeableList
{
    public class GetChargeableListQuery : IRequest<ResponseModel<List<ChargeablesDto>>>
    {
        public Guid RatePlanId { get; set; }
    }
}
