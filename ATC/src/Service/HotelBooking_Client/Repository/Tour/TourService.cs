using HotelBooking_Client.Interface;
using HotelBooking_Client.Interface.Tour;
using HotelBooking_Client.Models.Common;
using HotelBooking_Client.Models.Tour;

namespace HotelBooking_Client.Repository.Tour
{
    public class TourService : ITourService
    {
        private readonly IClientService _client;

        public TourService(IClientService client)
        {
            _client = client;
        }

        public async Task<TourListPaginationModel> GetAll(TourListPaginationModel query)
        {
            var data = await _client.PostAsync<ResponseModel<TourListPaginationModel>>($"Tour/GetList", query);
            return data.Data;
        }

        public async Task<TourListModel> GetDetail(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<TourListModel>>($"Tour/GetDetail?Id={Id}");
            return data.Data;
        }

        public async Task<string> GetContent(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<string>>($"Tour/GetContent?Id={Id}");
            return data.Data;
        }
    }
}
