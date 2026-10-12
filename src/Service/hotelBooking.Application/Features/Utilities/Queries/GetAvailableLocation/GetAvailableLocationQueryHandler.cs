using hotelBooking.Application.Common.AppSession;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Contracts.Persistence.TravelPrologues;
using hotelBooking.Domain.Entities.Utilities.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Utilities.Queries.GetAvailableLocation
{
    public class GetAvailableLocationQueryHandler : IRequestHandler<GetAvailableLocationQuery, ResponseModel<List<AvailableLocationDto>>>
    {
        private readonly IRepositoryManager _repository;
        private readonly ICurrentUser _current;
        private readonly ITravelAffiliateHotelRepository _tpService;

        public GetAvailableLocationQueryHandler(IRepositoryManager repository, ICurrentUser current, ITravelAffiliateHotelRepository tpService)
        {
            _repository = repository;
            _current = current;
            _tpService = tpService;
        }

        public async Task<ResponseModel<List<AvailableLocationDto>>> Handle(GetAvailableLocationQuery request, CancellationToken cancellationToken)
        {
            var userId = _current.GetUserId();
            var data = (await _repository.hotelSearchService.GetLocation(request, userId == new Guid() ? null : userId)).Where(a=>a.CityName!=null ||  (a.HotelId!=null && a.HotelId!= Guid.Empty)).ToList();

            var travelPrologueHotels = await _tpService.GetHotelsBySearch(request.SearchKey ?? "");
            if (travelPrologueHotels.Count > 0)
            {
                var searchKeyLower = request.SearchKey?.ToLower() ?? "";

                var cityDistinct = travelPrologueHotels.Select(a => new
                {
                    City = a.CityName,
                    Country = a.CountryName
                }).Distinct();

                var cityResults = cityDistinct
                    .Where(a => !data
                        .Where(c => !string.IsNullOrEmpty(c.CityName))
                        .Select(c => c.CityName?.ToLower())
                        .Contains(a.City.ToLower())
                    )
                    .Select(a => new AvailableLocationDto
                    {
                        CityName = a.City,
                        Name = $"{a.City}, {a.Country}"
                    });

                var hotelResults = travelPrologueHotels.Select(a => new AvailableLocationDto
                {
                    Name = a.HotelName,
                    TpHotelId = a.TpHotelId,
                });

                // Check if the search key matches more closely to a hotel name than a city name
                bool searchMatchesHotel = travelPrologueHotels
                    .Any(a => a.HotelName?.ToLower().Contains(searchKeyLower) == true);

                bool searchMatchesCity = travelPrologueHotels
                    .Any(a => a.CityName?.ToLower().Contains(searchKeyLower) == true);

                if (searchMatchesHotel && !searchMatchesCity)
                {
                    // Hotel search: hotels first, then cities
                    data.AddRange(hotelResults);
                    data.AddRange(cityResults);
                }
                else
                {
                    // City search (or ambiguous): cities first, then hotels
                    data.AddRange(cityResults);
                    data.AddRange(hotelResults);
                }
            }


            return new ResponseModel<List<AvailableLocationDto>>()
            {
                Data = data.OrderByDescending(x => x.IsSearched).GroupBy(x => x.Name).Select(g => g.First()).ToList(),
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
