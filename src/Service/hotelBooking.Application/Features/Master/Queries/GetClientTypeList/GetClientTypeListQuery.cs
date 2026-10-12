using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Master.Queries.GetClientTypeList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetClientTypeList
{
    public class GetClientTypeListQuery : PaginationModel, IRequest<ResponseModel<ClientTypePaginationDto>>
    {
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
    }
}
