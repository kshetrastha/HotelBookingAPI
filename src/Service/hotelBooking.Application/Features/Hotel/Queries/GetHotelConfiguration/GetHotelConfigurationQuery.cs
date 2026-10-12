using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelConfiguration.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelConfiguration
{
    public class GetHotelConfigurationQuery : IRequest<ResponseModel<HotelConfigurationDetailModel>>
    {
        public Guid HotelId { get; set; }
    }

}
