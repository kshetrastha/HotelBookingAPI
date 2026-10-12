using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetRoomAttributeDetail
{
    public class GetRoomAttributeDetailQuery : IRequest<ResponseModel<RoomAttributeDto>>
    {
        public Guid Id { get; set; }
    }
}
