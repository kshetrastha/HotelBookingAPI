using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.RoomRates.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetRestrictionDetail
{
    public class GetRestrictionDetailQuery : IRequest<ResponseModel<HotelRestrictionDetailModel>>
    {
        public Guid Id { get; set; }
    }
}
