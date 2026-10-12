using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelAddressDetail
{
    public class GetHotelAddressDetailQuery : IRequest<ResponseModel<HotelAddressDto>>
    {
        public Guid Id { get; set; }
    }
}
