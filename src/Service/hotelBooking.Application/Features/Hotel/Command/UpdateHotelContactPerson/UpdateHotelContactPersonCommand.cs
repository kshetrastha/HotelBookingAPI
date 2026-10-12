using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.UpdateHotelContactPerson
{
    public class UpdateHotelContactPersonCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public Guid ContactType { get; set; }
        public required string Phone { get; set; }
        public required string Email { get; set; }
        public Guid HotelDetailsId { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
