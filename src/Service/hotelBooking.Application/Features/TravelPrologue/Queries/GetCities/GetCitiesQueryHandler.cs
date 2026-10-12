using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.TravelPrologue;
using hotelBooking.Application.Models.TravelPrologue;
using MediatR;

namespace hotelBooking.Application.Features.TravelPrologue.Queries.GetCities
{
    public class GetCitiesQueryHandler : IRequestHandler<GetCitiesQuery, ResponseModel<List<PrologueCity>>>
    {
        private readonly ITravelPrologueService _travelPrologueService;

        public GetCitiesQueryHandler(ITravelPrologueService travelPrologueService)
        {
            _travelPrologueService = travelPrologueService;
        }

        public async Task<ResponseModel<List<PrologueCity>>> Handle(GetCitiesQuery request, CancellationToken cancellationToken)
        {
            var result = await _travelPrologueService.GetCitiesAsync(request.CountryCode, request.GetCitiesEndpoint);
            return new ResponseModel<List<PrologueCity>>
            {
                Succeeded = true,
                Data = result.Cities.ToList(),
                Message = "Fetched successfully"
            };
        }
    }
}
