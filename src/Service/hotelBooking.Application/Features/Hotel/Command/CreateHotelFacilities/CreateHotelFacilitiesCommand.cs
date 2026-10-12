using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.CreateHotelFacilities
{
    public class CreateHotelFacilitiesCommand : IRequest<ResponseModel<string>>
    {
        public required List<HotelFacilitiesCreateModal> FacilitiesList { get; set; }
    }
    public class HotelFacilitiesCreateModal
    {
        public Guid FacilitiesId { get; set; }
        public bool IsProvided { get; set; }
        public bool IsPaid { get; set; }
        public double? Price { get; set; }
        public Guid HotelDetailsId { get; set; }
    }
}
