using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeleteRoomAttribute
{
    public class DeleteRoomAttributeCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
    }
}
