using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.RoomRates.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetRestrictionListDetail
{
    public class GetRestrictionListDetailQuery : IRequest<ResponseModel<List<HotelRestrictionDetailModel>>>
    {
        public List<Guid> Id { get; set; }
    }
}
