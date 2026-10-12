using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Region.Queries.GetCountryState.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Region.Queries.GetCountryState
{
    public class GetCountryStateQuery : PaginationModel, IRequest<ResponseModel<StatePaginationDto>>
    {
        public string? Keyword { get; set; }
        public int CountryId { get; set; }
    }
}
