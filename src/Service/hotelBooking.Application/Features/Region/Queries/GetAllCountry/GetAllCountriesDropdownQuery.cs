using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Region.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Region.Queries.GetAllCountry
{
    public class GetAllCountriesDropdownQuery : IRequest<ResponseModel<List<RegionDropdownModel>>>
    {

    }
}
