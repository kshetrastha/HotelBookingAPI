using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Destination.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Client.Queries.TopDestination
{
    public class TopDestinationQuery : IRequest<ResponseModel<List<TopDestinationDto>>>
    {
        public string? Origin { get; set; }
    }
}
