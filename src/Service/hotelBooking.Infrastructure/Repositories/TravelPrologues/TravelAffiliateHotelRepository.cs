using hotelBooking.Application.Contracts.Persistence.TravelPrologues;
using hotelBooking.Domain.Entities.TravelPrologue;
using hotelBooking.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Infrastructure.Repositories.TravelPrologues
{
    // Hotels are written by the Travel Affiliate sync (TravelAffiliateSyncService); this repository only reads.
    public class TravelAffiliateHotelRepository : ITravelAffiliateHotelRepository
    {
        private readonly RepositoryContext _context;

        public TravelAffiliateHotelRepository(RepositoryContext context)
        {
            _context = context;
        }

        public async Task<List<TravelAffiliateHotels>> GetHotelsBySearch(string SearchKeyword, int take = 50)
        {
            if (string.IsNullOrWhiteSpace(SearchKeyword) || SearchKeyword.Trim().Length < 2)
            {
                return new List<TravelAffiliateHotels>();
            }
            var keyword = SearchKeyword.Trim();
            return await _context.TravelAffiliateHotels.AsNoTracking()
                .Where(a => a.IsActive && !a.IsDeleted &&
                            (a.CityName.Contains(keyword) || a.CountryName.Contains(keyword) || a.HotelName.Contains(keyword)))
                .OrderBy(a => a.CityName.StartsWith(keyword) ? 0 : a.HotelName.StartsWith(keyword) ? 1 : 2)
                .ThenBy(a => a.HotelName)
                .Take(take)
                .ToListAsync();
        }
    }
}
