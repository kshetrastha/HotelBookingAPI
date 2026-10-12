using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Command.DeleteInventoryConfiguration
{
    public class DeleteInventoryConfigurationCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
    }
}
