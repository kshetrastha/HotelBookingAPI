using hotelBooking.Application.Common.Caching;
using hotelBooking.Application.Contracts.Infrastructure.TravelPrologue;
using hotelBooking.Application.Contracts.Persistence.TravelPrologues;
using hotelBooking.Application.Features.TravelPrologue.Queries.GetHotelList;
using hotelBooking.Domain.Entities.TravelPrologue;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Shared.TravelPrologueModel;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace hotelBooking.Infrastructure.Repositories.TravelPrologues
{
    public class TravelAffiliateHotelDetailRepository : ITravelAffiliateHotelDetailRepository
    {
        private readonly ICacheService _cache;
        private readonly string CacheKey = "TravelAffiliates_ALLHotelDetails_Key";
        private readonly RepositoryContext _context;
        private readonly ITravelPrologueService _travelPrologueService;


        public TravelAffiliateHotelDetailRepository(ICacheService cache, RepositoryContext context, ITravelPrologueService travelPrologueService)
        {
            _cache = cache;
            _context = context;
            _travelPrologueService = travelPrologueService;
        }

        public async Task RefreshHotelDetailFromApi()
        {
            // hotel list must already be synced (TravelAffiliateHotelRepository.RefreshHotelFromApi)
            var hotelList = await _context.TravelAffiliateHotels
                .Where(a => a.IsActive && !a.IsDeleted)
                .ToListAsync();
            if (hotelList.Count == 0)
            {
                return;
            }

            // canonical stay used for the indicative price snapshot: 30 days out, 1 night, 2 adults, 1 room
            var priceCheckIn = DateOnly.FromDateTime(DateTime.UtcNow.Date.AddDays(30));
            var priceCheckOut = priceCheckIn.AddDays(1);
            var details = new List<TravelAffiliateHotelDetails>();
            foreach (var hotel in hotelList)
            {
                try
                {
                    var content = await _travelPrologueService.GetHotelDetailByHotelIdAsync(
                        hotel.TpHotelId,
                        priceCheckIn.ToString("yyyy-MM-dd"),
                        priceCheckOut.ToString("yyyy-MM-dd"),
                        1, 0, 1, "SG",
                        new List<SearchPAXModel>
                        {
                            new SearchPAXModel { Adult=1 ,Child=0,RoomNumber=1}
                        });
                    if (content == null || content.LstRooms.Count == 0)
                    {
                        continue;
                    }
                    var hotelRooms = content.LstRooms;
                    var images = content.LstHotelImages;
                    var lstRoomDetails = content.LstRooms.SelectMany(x => x.LstRoomDetails).ToList();
                    var cheapestRoom = lstRoomDetails.OrderBy(x => x.TotalCostInclusive).FirstOrDefault();

                    var cheapestRoomPrice = (decimal)(content.LstRooms.Min(x => x.LstRoomDetails.Min(x => x.TotalCostInclusive)));
                    details.Add(new TravelAffiliateHotelDetails
                    {
                        TpHotelId = hotel.TpHotelId,
                        HotelName = !string.IsNullOrEmpty(content?.HotelName) ? content.HotelName : hotel.HotelName,
                        Description = content?.Description,
                        Address = content?.street1,
                        PostalCode = content?.postalCode,
                        Latitude = content?.latitude ?? 0,
                        Longitude = content?.longitude ?? 0,
                        StarRating = content?.StarRating.ToString(),
                        CityName = hotel.CityName,
                        CityId = hotel.CityId,
                        TPCityId = hotel.TPCityId,
                        CountryName = hotel.CountryName,
                        CountryId = hotel.CountryId,
                        ImagesJson = GetImagesJson(images),
                        RawContentJson = content != null ? JsonSerializer.Serialize(content) : null,
                        MinPrice = cheapestRoomPrice,
                        PriceCurrency = cheapestRoom?.Currency,
                        PriceCheckIn = priceCheckIn.ToDateTime(TimeOnly.MinValue),
                        PriceCheckOut = priceCheckOut.ToDateTime(TimeOnly.MinValue),
                        PriceInfoJson = hotelRooms.Count > 0 ? JsonSerializer.Serialize(hotelRooms) : null,
                        LastSyncedDate = DateTime.UtcNow
                    });
                }
                catch
                {
                    continue;
                }
            }


            if (details.Count > 0)
            {
                await AddRangeAsync(details);
            }
        }

        public async Task<List<TravelAffiliateHotelDetails>> GetHotelsByCityName(string cityName)
        {
            var hotels = await GetCachedHotels();
            return hotels.Where(a =>
                    a.CityName.Equals(cityName, StringComparison.OrdinalIgnoreCase)
                    && a.IsActive && !a.IsDeleted)
                .ToList();
        }

        public async Task<TravelAffiliateHotelDetails?> GetByTpHotelId(string tpHotelId)
        {
            var hotels = await GetCachedHotels();
            return hotels.FirstOrDefault(a => a.TpHotelId == tpHotelId && a.IsActive && !a.IsDeleted);
        }
        public async Task<List<TravelAffiliateHotelDetails>> GetListByTpHotelId(List<string> tpHotelIds)
        {
            var hotels = await GetCachedHotels();
            return hotels.Where(a => tpHotelIds.Contains(a.TpHotelId) && a.IsActive && !a.IsDeleted).ToList();
        }
        private static string? GetImagesJson(List<TravelPrologueHotelImage> images)
        {
            return JsonSerializer.Serialize(images);
        }

        private async Task AddRangeAsync(List<TravelAffiliateHotelDetails> details)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                await _context.TravelAffiliateHotelDetails.ExecuteDeleteAsync();
                await _context.TravelAffiliateHotelDetails.AddRangeAsync(details);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                 
                await _cache.RemoveAsync(CacheKey);
                await _cache.SetAsync(CacheKey, details, TimeSpan.FromHours(25));
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async Task<List<TravelAffiliateHotelDetails>> GetCachedHotels()
        {
            var cachedata = await _cache.GetAsync<List<TravelAffiliateHotelDetails>>(CacheKey);
            if (cachedata != null)
            {
                return cachedata;
            }
            var hotels = await _context.TravelAffiliateHotelDetails.ToListAsync();
            await _cache.RemoveAsync(CacheKey);
            await _cache.SetAsync(CacheKey, hotels, TimeSpan.FromHours(25));
            return hotels;
        }
    }
}
