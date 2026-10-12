using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Region.Queries.GetCountriesPaged.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Region.Queries.GetCountriesPaged
{
    public class GetCountriesPagedQuery : PaginationModel,IRequest<ResponseModel<CountriesPaginationModel>>
    {
        public string? Keyword { get; set; }
        public bool GetOnlyTravelAffiliate { get; set; }
    }
}
