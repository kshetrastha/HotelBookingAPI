using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetAmenitiesDetail
{
    public class GetAmenitiesDetailQuery : IRequest<ResponseModel<HotelAmenitiesDto>>
    {
        public required Guid HotelId { get; set; }
        public required Guid AnemitiesId { get; set; }
    }
}
