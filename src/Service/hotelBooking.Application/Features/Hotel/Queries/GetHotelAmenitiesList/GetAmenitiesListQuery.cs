using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelAmenitiesList
{
    public class GetHotelAmenitiesListQuery : IRequest<ResponseModel<List<HotelAmenitiesDto>>>
    {
        public Guid HotelId { get; set; }
    }
}
