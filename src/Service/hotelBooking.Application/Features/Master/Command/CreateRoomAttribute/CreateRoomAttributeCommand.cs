using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.CreateRoomAttribute
{
    public class CreateRoomAttributeCommand : MasterCreateModel, IRequest<ResponseModel<string>>
    {
    }
}
