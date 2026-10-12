using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRates.Queries.GetAllAllotment.Model;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetAllAllotment
{
    public class GetRatePlanAllotmentQuery:IRequest<ResponseModel<List<AllotmentDetailModel>>>
    {
        public Guid RatePlanId { get; set; }
        public Guid RoomTypeId { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
    }
}
