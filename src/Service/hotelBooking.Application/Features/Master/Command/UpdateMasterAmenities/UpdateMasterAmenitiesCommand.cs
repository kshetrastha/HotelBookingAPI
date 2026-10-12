using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.UpdateMasterAmenities
{
    public class UpdateMasterAmenitiesCommand : MasterUpdateModel,IRequest<ResponseModel<string>>
    {
    }
}
