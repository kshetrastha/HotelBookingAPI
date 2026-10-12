using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Models.TravelPrologue;
using MediatR;

namespace hotelBooking.Application.Features.TravelPrologue.Queries.GetCities
{
    public class GetCitiesQuery : IRequest<ResponseModel<List<PrologueCity>>>
    {
        public string CountryCode { get; set; } = string.Empty;
        public string GetCitiesEndpoint { get; set; } = string.Empty;
    }
}
