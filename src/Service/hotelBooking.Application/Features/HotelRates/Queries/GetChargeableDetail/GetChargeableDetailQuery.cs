using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRates.Queries.GetChargeableDetail.Model;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetChargeableDetail
{
    public class GetChargeableDetailQuery : IRequest<ResponseModel<ChargeableDetailModel>>
    {
        public Guid Id { get; set; }
    }
}
