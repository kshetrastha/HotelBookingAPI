using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Region.Queries.GetCountyCities.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Region.Queries.GetCountyCities
{
    public class GetCountyCitiesQuery : PaginationModel, IRequest<ResponseModel<CitiesPaginationDto>>
    {
        public string? Keyword { get; set; }
        public int CountryId { get; set; }
        public int StateId { get; set; }
    }
}
