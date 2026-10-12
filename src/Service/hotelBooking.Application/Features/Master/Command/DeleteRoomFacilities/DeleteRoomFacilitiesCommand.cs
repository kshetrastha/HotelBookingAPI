using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeleteRoomFacilities
{
    public class DeleteRoomFacilitiesCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
    }
}
