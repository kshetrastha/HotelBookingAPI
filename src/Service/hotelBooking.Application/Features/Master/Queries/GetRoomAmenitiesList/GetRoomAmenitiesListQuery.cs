using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Master.Queries.GetRoomAmenitiesList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetRoomAmenitiesList
{
    public class GetRoomAmenitiesListQuery : PaginationModel, IRequest<ResponseModel<RoomAmenitiesPaginationDto>>
    {
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
    }
}
