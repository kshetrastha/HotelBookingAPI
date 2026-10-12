using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRates.Queries.GetHotelCancellation.Model;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetCancellationListDetail
{
    public class GetCancellationListDetailQuery : IRequest<ResponseModel<List<HotelCancellationDetailModel>>>
    {
        public List<Guid> Id { get; set; }
    }
}
