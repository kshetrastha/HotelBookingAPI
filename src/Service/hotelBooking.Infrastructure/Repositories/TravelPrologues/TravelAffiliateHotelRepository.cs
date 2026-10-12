using hotelBooking.Application.Common.Caching;
using hotelBooking.Application.Contracts.Infrastructure.TravelPrologue;
using hotelBooking.Application.Contracts.Persistence.TravelPrologues;
using hotelBooking.Domain.Entities.Region.DatabaseModel;
using hotelBooking.Domain.Entities.TravelPrologue;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Shared.TravelPrologueModel;
using Microsoft.EntityFrameworkCore;
using System.Threading;

namespace hotelBooking.Infrastructure.Repositories.TravelPrologues
{
    public class TravelAffiliateHotelRepository : ITravelAffiliateHotelRepository
    {
        private readonly ICacheService _cache;
        private readonly string CacheKey = "TravelAffiliates_ALLHotels_Key";
        private readonly RepositoryContext _context;
        private readonly ITravelPrologueService _travePrologueService;

        public TravelAffiliateHotelRepository(ICacheService cache, RepositoryContext context, ITravelPrologueService travePrologueService)
        {
            _cache = cache;
            _context = context;
            _travePrologueService = travePrologueService;
        }

        public async Task AddRangeAsync(List<TravelAffiliateHotels> hotels)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                await _context.TravelAffiliateHotels.ExecuteDeleteAsync();

                await _context.TravelAffiliateHotels.AddRangeAsync(hotels);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                await _cache.RemoveAsync(CacheKey);
                await _cache.SetAsync(CacheKey, hotels, TimeSpan.FromHours(25));
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async Task SetCache()
        {
            var hotels = await _context.TravelAffiliateHotels.ToListAsync();
            await _cache.RemoveAsync(CacheKey);
            await _cache.SetAsync(CacheKey, hotels, TimeSpan.FromHours(25));
        }

        public async Task<List<TravelAffiliateHotels>> GetHotelsBySearch(string SearchKeyword)
        {
            var cachedata = await _cache.GetAsync<List<TravelAffiliateHotels>>(CacheKey);
            if (cachedata == null)
                await SetCache();
            return cachedata?.Where(a =>
                (
                a.CountryName.Contains(SearchKeyword, StringComparison.OrdinalIgnoreCase)
                 || a.CityName.Contains(SearchKeyword, StringComparison.OrdinalIgnoreCase)
                 || a.HotelName.Contains(SearchKeyword, StringComparison.OrdinalIgnoreCase)
                )

            &&
    a.IsActive && !a.IsDeleted)?.ToList() ?? new();
        }
        public async Task RefreshHotelFromApi()
        {
            try
            {
                var hotels = new List<TravelAffiliateHotels>();
                var countries = await _context.Country.Where(a => a.EnableTravelAffiliate).Include(a => a.State)?.ThenInclude(a => a.City)?.ToListAsync();
                foreach (var country in countries)
                {
                    var cities = country.State?
                        .SelectMany(s => s.City)
                        .ToList();
                    var cityresponse = await _travePrologueService.GetCityList(country.Alpha2Code ?? country.CountryName);
                    foreach (var item in cityresponse.Cities)
                    {
                        #region sync City IF not synced
                        var city = cities?.Where(x => x.CityName == item.CityName).FirstOrDefault();
                        if (city == null)
                        {
                            city = new Domain.Entities.Region.DatabaseModel.City
                            {
                                CityName = item.CityName,
                                TravelAffiliatesId = item.CityId,
                                StateId = cities.FirstOrDefault()?.StateId ?? 0

                            };
                            await _context.City.AddAsync(city);
                        }
                        else if (city.TravelAffiliatesId != item.CityId)
                        {
                            city.TravelAffiliatesId = item.CityId;
                            _context.City.Update(city);
                            
                        }
                        #endregion

                        var hotelResponse = await _travePrologueService.GetHotelListByCity(new TPGetHotelListByCityRequest
                        {

                            CityId = item.CityId,
                        });
                        if (hotelResponse.IsSuccess && hotelResponse.Hotels.Count() > 0)
                        {
                            hotels.AddRange(hotelResponse.Hotels.Select(a => new TravelAffiliateHotels
                            {
                                HotelName = a.HotelName,
                                TpHotelId = a.TpHotelId,
                                CityId = city.Id,
                                CityName = city.CityName,
                                CountryId = country.Id,
                                CountryName = country.CountryName,
                                TPCityId = city.TravelAffiliatesId,

                            }));
                        }


                    }
                }
                await _context.SaveChangesAsync();

                await AddRangeAsync(hotels);
            }
            catch (Exception ex)
            {

            }

        }

    }
}
