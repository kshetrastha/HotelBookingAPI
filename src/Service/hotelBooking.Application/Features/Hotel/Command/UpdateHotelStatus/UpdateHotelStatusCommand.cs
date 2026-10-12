using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.UpdateHotelStatus
{
    public class UpdateHotelStatusCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
