using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRates.Queries.GetSurChargeList.Model;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetSurchargeListDetail
{
    public class GetSurchargeListDetailQuery : IRequest<ResponseModel<List<SurChargeDetailModel>>>
    {
        public List<Guid> Id { get; set; }
    }
}
