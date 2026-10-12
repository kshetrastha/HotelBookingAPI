using HotelBooking_Client.Interface.Common;
using HotelBooking_Client.Models.Common;
using HotelBooking_Client.Models.PrologueAPI;

namespace HotelBooking_Client.Interface
{
    public interface IPrologueAPIService : ITransientService
    {
        Task<List<PrologueCity>> GetCitiesAsync(string CountryCode, CancellationToken cancellationToken = default);
        Task<SearchTpHotelListDetailsResponse> GetHotelLists(PTHotelSearchModel model);
        Task<Tp_HotelDetailsModel> GetHotelDetails(TPHotelDetailModel model);

    }
}
