using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.UpdateRoomFacilities
{
    public class UpdateRoomFacilitiesCommand : MasterUpdateModel,IRequest<ResponseModel<string>>
    {
    }
}
