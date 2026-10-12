using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Destination.Queries.PopularDestinationPaginated.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Destination.Queries.PopularDestinationPaginated
{
    public class PopularDestinationPaginatedQuery : PaginationModel, IRequest<ResponseModel<PopularDestinationPaginationDto>>
    {
        public Guid? Id { get; set; }
        public string? Origin { get; set; }
    }
}
