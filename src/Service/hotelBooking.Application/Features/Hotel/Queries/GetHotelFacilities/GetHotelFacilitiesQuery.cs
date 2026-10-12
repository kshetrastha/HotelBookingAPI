using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelFacilities
{
    public class GetHotelFacilitiesQuery : IRequest<ResponseModel<List<HotelFacilitiesDto>>>
    {
        public Guid HotelId { get; set; }
    }
}
