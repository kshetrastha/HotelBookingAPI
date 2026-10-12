using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Utilities.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Utilities.Queries.GetAvailableLocation
{
    public class GetAvailableLocationQuery : IRequest<ResponseModel<List<AvailableLocationDto>>>
    {
        public string? SearchKey { get; set; }
    }
}
