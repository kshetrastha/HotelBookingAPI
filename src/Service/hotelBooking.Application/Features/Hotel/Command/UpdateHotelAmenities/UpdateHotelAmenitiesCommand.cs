using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.UpdateHotelAmenities
{
    public class UpdateHotelAmenitiesCommand : IRequest<ResponseModel<string>>
    {
        public List<UpdateHotelAmenitiesModel> AmenitiesList { get; set; }
    }

    public class UpdateHotelAmenitiesModel
    {
        public Guid Id { get; set; }
        public Guid AmenitiesId { get; set; }
        public bool IsProvided { get; set; }
        public bool IsPaid { get; set; }
        public double? Price { get; set; }
        public Guid HotelDetailsId { get; set; }
    }
}
