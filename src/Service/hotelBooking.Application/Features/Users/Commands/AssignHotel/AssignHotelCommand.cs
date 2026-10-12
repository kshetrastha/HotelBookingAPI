using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Users.Commands.AssignHotel
{
    public class AssignHotelCommand : IRequest<ResponseModel<string>>
    {
        public Guid UserId { get; set; }
        public List<Guid> HotelId { get; set; }
    }
}
