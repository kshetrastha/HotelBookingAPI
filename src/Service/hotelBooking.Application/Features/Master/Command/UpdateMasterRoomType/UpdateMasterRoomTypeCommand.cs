using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.UpdateMasterRoomType
{
    public class UpdateMasterRoomTypeCommand : MasterUpdateModel,IRequest<ResponseModel<string>>
    {
    }
}
