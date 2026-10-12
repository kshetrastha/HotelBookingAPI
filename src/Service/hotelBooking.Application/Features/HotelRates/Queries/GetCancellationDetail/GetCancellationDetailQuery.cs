using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRates.Queries.GetHotelCancellation.Model;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetCancellationDetail
{
    public class GetCancellationDetailQuery : IRequest<ResponseModel<HotelCancellationDetailModel>>
    {
        public Guid Id { get; set; }
    }
}
