using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.CreateHotelAmenities
{
    public class CreateHotelAmenitiesCommand : IRequest<ResponseModel<string>>
    {
        public Guid AmenitiesId { get; set; }
        public bool IsProvided { get; set; }
        public bool IsPaid { get; set; }
        public double? Price { get; set; }
        public Guid HotelDetailsId { get; set; }
    }
}
