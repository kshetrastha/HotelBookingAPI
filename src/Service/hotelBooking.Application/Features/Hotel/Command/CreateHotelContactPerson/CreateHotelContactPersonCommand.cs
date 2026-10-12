using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.CreateHotelContactPerson
{
    public class CreateHotelContactPersonCommand : IRequest<ResponseModel<string>>
    {
        public required string Name { get; set; }
        public Guid ContactType { get; set; }
        public required string Phone { get; set; }
        public required string Email { get; set; }
        public Guid HotelDetailsId { get; set; }
    }
}
