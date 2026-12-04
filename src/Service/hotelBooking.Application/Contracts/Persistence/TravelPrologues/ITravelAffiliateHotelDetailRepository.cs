using hotelBooking.Domain.Entities.TravelPrologue;

namespace hotelBooking.Application.Contracts.Persistence.TravelPrologues
{
    public class TravelAffiliateSearchPage
    {
        public int Total { get; set; }
        public List<TravelAffiliateHotelDetails> Hotels { get; set; } = new();
    }

    public interface ITravelAffiliateHotelDetailRepository
    {
        Task<TravelAffiliateHotelDetails?> GetByTpHotelId(string tpHotelId);
        Task<List<TravelAffiliateHotelDetails>> GetListByTpHotelId(List<string> tpHotelIds);
        Task<List<TravelAffiliateHotelRoomPrice>> GetRoomPrices(string tpHotelId);

        /// <summary>
        /// Stored Travel Affiliate hotels of the given TP cities for the search listing,
        /// cheapest stored "starting from" price first.
        /// </summary>
        Task<TravelAffiliateSearchPage> SearchByCity(List<int> tpCityIds, List<string> excludeTpHotelIds, bool includeWithoutPrice, int skip, int take);
    }
}
