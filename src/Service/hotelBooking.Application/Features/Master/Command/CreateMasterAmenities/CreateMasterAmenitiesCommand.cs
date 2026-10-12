using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.CreateMasterAmenities
{
    public class CreateMasterAmenitiesCommand : MasterCreateModel,IRequest<ResponseModel<string>>
    {
    }
}
