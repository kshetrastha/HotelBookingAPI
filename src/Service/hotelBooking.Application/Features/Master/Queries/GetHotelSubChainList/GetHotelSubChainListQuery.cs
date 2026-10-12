using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Master.Queries.GetHotelSubChainList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetHotelSubChainList
{
    public class GetHotelSubChainListQuery : PaginationModel, IRequest<ResponseModel<HotelSubChainPaginationDto>>
    {
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
    }
}
