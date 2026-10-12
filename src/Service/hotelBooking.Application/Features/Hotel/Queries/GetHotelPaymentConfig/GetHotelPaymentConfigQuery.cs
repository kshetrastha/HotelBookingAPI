using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelPaymentConfig
{
    public class GetHotelPaymentConfigQuery : IRequest<ResponseModel<HotelPaymentConfigDto>>
    {
        public Guid HotelDetailsId { get; set; }
    }
}
