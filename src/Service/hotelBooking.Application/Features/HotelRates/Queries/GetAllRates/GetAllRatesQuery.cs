using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRates.Queries.GetAllRates.Model;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetAllRates
{
    public class GetAllRatesQuery : IRequest<ResponseModel<List<RatesDetailModel>>>
    {
        public Guid RatePlanId { get; set; }
        public Guid RoomTypeId { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
    }
}
