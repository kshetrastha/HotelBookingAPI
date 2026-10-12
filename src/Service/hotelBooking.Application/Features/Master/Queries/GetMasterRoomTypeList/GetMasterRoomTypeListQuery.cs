using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Master.Queries.GetMasterRoomTypeList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetMasterRoomTypeList
{
    public class GetMasterRoomTypeListQuery : PaginationModel,IRequest<ResponseModel<RoomTypePaginationDto>>
    {
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
    }
}
