using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.UpdateMasterFacilities
{
    public class UpdateMasterFacilitiesCommand : MasterUpdateModel,IRequest<ResponseModel<string>>
    {
    }
}
