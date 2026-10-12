using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.CreateMasterRoomType
{
    public class CreateMasterRoomTypeCommand : MasterCreateModel,IRequest<ResponseModel<string>>
    {
    }
}
