using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Master.Queries.GetRoomAttributeList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetRoomAttributeList
{
    public class GetRoomAttributeListQuery : PaginationModel, IRequest<ResponseModel<RoomAttributePaginationDto>>
    {
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
    }
}
