using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.CreateMasterFacilities
{
    public class CreateMasterFacilitiesCommand : MasterCreateModel,IRequest<ResponseModel<string>>
    {
    }
}
