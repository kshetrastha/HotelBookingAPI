using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Region.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Region.Queries.GetCityDropdown
{
    public class GetCityDropdownQuery : IRequest<ResponseModel<List<RegionDropdownModel>>>
    {
        public int? StateId { get; set; }
        public string? Keyword { get; set; }
        public int? CityId { get; set; }
    }
}
