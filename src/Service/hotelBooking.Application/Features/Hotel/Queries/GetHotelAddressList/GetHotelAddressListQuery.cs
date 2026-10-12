using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelAddressList
{
    public class GetHotelAddressListQuery : IRequest<ResponseModel<List<HotelAddressDto>>>
    {
        public Guid HotelId { get; set; }
    }
}
