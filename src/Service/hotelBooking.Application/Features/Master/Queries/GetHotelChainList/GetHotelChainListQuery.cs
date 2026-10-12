using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Master.Queries.GetHotelChainList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetHotelChainList
{
    public class GetHotelChainListQuery : PaginationModel, IRequest<ResponseModel<HotelChainPaginationDto>>
    {
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
    }
}
