using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Region.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Region.Queries.GetCountriesDropdown
{
    public class GetCountriesDropdownQuery : IRequest<ResponseModel<List<RegionDropdownModel>>>
    {
        public string? Keyword { get; set; }
        public int? CountryId { get; set; }
    }
}
