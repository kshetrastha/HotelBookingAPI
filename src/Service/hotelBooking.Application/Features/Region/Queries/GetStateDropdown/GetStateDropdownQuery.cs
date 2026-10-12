using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Region.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Region.Queries.GetStateDropdown
{
    public class GetStateDropdownQuery : IRequest<ResponseModel<List<RegionDropdownModel>>>
    {
        public int CountryId { get; set; }
        public string? Keyword { get; set; }
        public int? StateId { get; set; }
    }
}
