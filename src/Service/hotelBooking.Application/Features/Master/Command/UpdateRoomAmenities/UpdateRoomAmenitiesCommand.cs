using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.UpdateRoomAmenities
{
    public class UpdateRoomAmenitiesCommand : MasterUpdateModel, IRequest<ResponseModel<string>>
    {
    }
}
