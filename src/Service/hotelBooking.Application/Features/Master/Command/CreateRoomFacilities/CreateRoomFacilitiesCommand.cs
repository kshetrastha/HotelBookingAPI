using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.CreateRoomFacilities
{
    public class CreateRoomFacilitiesCommand : MasterCreateModel,IRequest<ResponseModel<string>>
    {
    }
}
