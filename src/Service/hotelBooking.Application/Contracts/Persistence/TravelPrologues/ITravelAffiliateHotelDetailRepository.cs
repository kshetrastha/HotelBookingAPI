using hotelBooking.Domain.Entities.TravelPrologue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Contracts.Persistence.TravelPrologues
{
    public interface ITravelAffiliateHotelDetailRepository
    {
        Task RefreshHotelDetailFromApi();
        Task<List<TravelAffiliateHotelDetails>> GetHotelsByCityName(string cityName);
        Task<TravelAffiliateHotelDetails?> GetByTpHotelId(string tpHotelId);
        Task<List<TravelAffiliateHotelDetails>> GetListByTpHotelId(List<string> tpHotelIds);
    }
}
