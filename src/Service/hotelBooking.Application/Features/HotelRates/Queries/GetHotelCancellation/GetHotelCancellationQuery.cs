using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRates.Queries.GetHotelCancellation.Model;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetHotelCancellation
{
    public class GetHotelCancellationQuery : IRequest<ResponseModel<List<HotelCancellationDetailModel>>>
    {
        public Guid RatePlanId { get; set; }
    }
}
