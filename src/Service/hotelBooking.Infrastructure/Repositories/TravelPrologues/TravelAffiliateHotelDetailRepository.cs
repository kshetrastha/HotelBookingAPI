using hotelBooking.Application.Contracts.Persistence.TravelPrologues;
using hotelBooking.Domain.Entities.TravelPrologue;
using hotelBooking.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Infrastructure.Repositories.TravelPrologues
{
    // Hotel details and prices are written by the Travel Affiliate sync (TravelAffiliateSyncService); this repository only reads.
    public class TravelAffiliateHotelDetailRepository : ITravelAffiliateHotelDetailRepository
    {
        private readonly RepositoryContext _context;

        public TravelAffiliateHotelDetailRepository(RepositoryContext context)
        {
            _context = context;
        }

        public async Task<TravelAffiliateHotelDetails?> GetByTpHotelId(string tpHotelId)
        {
            return await _context.TravelAffiliateHotelDetails.AsNoTracking()
                .Where(a => a.TpHotelId == tpHotelId && !a.IsDeleted)
                .OrderByDescending(a => a.LastSyncedDate)
                .FirstOrDefaultAsync();
        }

        public async Task<List<TravelAffiliateHotelDetails>> GetListByTpHotelId(List<string> tpHotelIds)
        {
            var result = new List<TravelAffiliateHotelDetails>();
            foreach (var chunk in tpHotelIds.Distinct().Chunk(500))
            {
                result.AddRange(await _context.TravelAffiliateHotelDetails.AsNoTracking()
                    .Where(a => chunk.Contains(a.TpHotelId) && a.IsActive && !a.IsDeleted)
                    .ToListAsync());
            }
            return result;
        }

        public async Task<List<TravelAffiliateHotelRoomPrice>> GetRoomPrices(string tpHotelId)
        {
            return await _context.TravelAffiliateHotelRoomPrices.AsNoTracking()
                .Where(a => a.TpHotelId == tpHotelId)
                .OrderBy(a => a.Price)
                .ToListAsync();
        }

        public async Task<TravelAffiliateSearchPage> SearchByCity(List<int> tpCityIds, List<string> excludeTpHotelIds, bool includeWithoutPrice, int skip, int take)
        {
            if (tpCityIds.Count == 0)
            {
                return new TravelAffiliateSearchPage();
            }

            var query = _context.TravelAffiliateHotelDetails.AsNoTracking()
                .Where(a => a.TPCityId != null && tpCityIds.Contains(a.TPCityId.Value) && a.IsActive && !a.IsDeleted);
            if (!includeWithoutPrice)
            {
                query = query.Where(a => a.MinPrice != null && a.MinPrice > 0);
            }
            if (excludeTpHotelIds.Count > 0)
            {
                query = query.Where(a => !excludeTpHotelIds.Contains(a.TpHotelId));
            }

            var total = await query.CountAsync();
            var hotels = take <= 0 ? new List<TravelAffiliateHotelDetails>() : await query
                .OrderBy(a => a.MinPrice == null ? 1 : 0)
                .ThenBy(a => a.MinPrice)
                .ThenBy(a => a.HotelName)
                .Skip(skip)
                .Take(take)
                .ToListAsync();

            return new TravelAffiliateSearchPage { Total = total, Hotels = hotels };
        }
    }
}
