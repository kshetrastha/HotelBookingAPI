using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetHotelSubChainDetail
{
    public class GetHotelSubChainDetailQuery : IRequest<ResponseModel<HotelSubChainDto>>
    {
        public Guid Id { get; set; }
    }
}
