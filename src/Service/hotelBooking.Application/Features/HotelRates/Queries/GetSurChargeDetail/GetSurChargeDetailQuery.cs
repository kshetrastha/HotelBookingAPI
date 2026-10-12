using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRates.Queries.GetSurChargeList.Model;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetSurChargeDetail
{
    public class GetSurChargeDetailQuery : IRequest<ResponseModel<SurChargeDetailModel>>
    {
        public Guid Id { get; set; }
    }
}
