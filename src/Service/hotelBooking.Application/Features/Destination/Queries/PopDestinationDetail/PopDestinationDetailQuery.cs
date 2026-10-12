using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Destination.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Destination.Queries.PopDestinationDetail
{
    public class PopDestinationDetailQuery : IRequest<ResponseModel<PopularDestinationDto>>
    {
        public Guid Id { get; set; }
        public string? Origin { get; set; } = string.Empty;
    }
}
