using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetRoomFacilitiesDetail
{
    public class GetRoomFacilitiesDetailQuery : IRequest<ResponseModel<RoomFacilitiesDto>>
    {
        public Guid Id { get; set; }
    }
}
