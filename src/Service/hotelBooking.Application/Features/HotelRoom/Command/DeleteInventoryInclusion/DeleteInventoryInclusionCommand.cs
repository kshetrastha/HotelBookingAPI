using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Command.DeleteInventoryInclusion
{
    public class DeleteInventoryInclusionCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
    }
}
