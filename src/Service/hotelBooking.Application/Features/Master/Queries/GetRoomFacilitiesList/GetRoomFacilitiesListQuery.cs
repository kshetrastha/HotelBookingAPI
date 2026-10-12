using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Master.Queries.GetRoomFacilitiesList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetRoomFacilitiesList
{
    public class GetRoomFacilitiesListQuery : PaginationModel, IRequest<ResponseModel<RoomFacilitiesPaginationDto>>
    {
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
    }
}
