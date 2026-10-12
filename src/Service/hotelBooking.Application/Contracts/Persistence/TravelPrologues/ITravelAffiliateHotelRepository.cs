using hotelBooking.Domain.Entities.TravelPrologue;

namespace hotelBooking.Application.Contracts.Persistence.TravelPrologues
{
    public interface ITravelAffiliateHotelRepository
    {
        Task RefreshHotelFromApi();
        Task<List<TravelAffiliateHotels>> GetHotelsBySearch(string SearchKeyword);
    }
}
