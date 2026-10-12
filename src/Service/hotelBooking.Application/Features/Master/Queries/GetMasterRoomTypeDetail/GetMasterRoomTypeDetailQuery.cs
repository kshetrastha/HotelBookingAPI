using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetMasterRoomTypeDetail
{
    public class GetMasterRoomTypeDetailQuery : IRequest<ResponseModel<RoomTypeDto>>
    {
        public Guid Id { get; set; }
    }
}
