using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Command.DeleteInventory
{
    public class DeleteInventoryCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
    }
}
