using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.CreateRoomAmenities
{
    public class CreateRoomAmenitiesCommand : MasterCreateModel ,IRequest<ResponseModel<string>>
    {
    }
}
