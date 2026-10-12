using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeleteMasterRoomType
{
    public class DeleteMasterRoomTypeCommand : IRequest<ResponseModel<string>>
    {
        public required Guid Id { get; set; }

    }
}
