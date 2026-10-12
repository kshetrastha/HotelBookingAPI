using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelName.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelName
{
    public class GetHotelNameQuery : IRequest<ResponseModel<HotelNameDto>>
    {
        public Guid HotelId { get; set; }
    }
}
