using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.UpdateRoomAttribute
{
    public class UpdateRoomAttributeCommand : MasterUpdateModel, IRequest<ResponseModel<string>>
    {
    }
}
