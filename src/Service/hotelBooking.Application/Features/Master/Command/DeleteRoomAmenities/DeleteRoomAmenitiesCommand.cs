using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeleteRoomAmenities
{
    public class DeleteRoomAmenitiesCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
    }
}
