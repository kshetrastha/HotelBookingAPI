using hotelBooking.Domain.Entities.TravelPrologue;

namespace hotelBooking.Application.Contracts.Persistence.TravelPrologues
{
    public interface ITravelAffiliateHotelRepository
    {
        /// <summary>Active hotels whose name, city or country contains the keyword (autocomplete).</summary>
        Task<List<TravelAffiliateHotels>> GetHotelsBySearch(string SearchKeyword, int take = 50);
    }
}
