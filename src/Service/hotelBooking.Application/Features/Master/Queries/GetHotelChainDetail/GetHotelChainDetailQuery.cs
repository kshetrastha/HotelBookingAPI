using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetHotelChainDetail
{
    public class GetHotelChainDetailQuery : IRequest<ResponseModel<HotelChainDto>>
    {
        public Guid Id { get; set; }
    }
}
