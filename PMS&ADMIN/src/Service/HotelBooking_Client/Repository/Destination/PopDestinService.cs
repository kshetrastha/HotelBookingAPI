using HotelBooking_Client.Interface;
using HotelBooking_Client.Interface.Destination;
using HotelBooking_Client.Models.Common;
using HotelBooking_Client.Models.Destination;

namespace HotelBooking_Client.Repository.Destination
{
    public class PopDestinService : IPopDestinService
    {
        private readonly IClientService _client;

        public PopDestinService(IClientService client)
        {
            _client = client;
        }

        public async Task<PopularDestinationPaginationModel> GetAll(PopularDestinationPaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<PopularDestinationPaginationModel>>("PopularDestination/GetList", model);
            return data.Data;
        }

        public async Task<PopularDestinationDetailViewModel> GetDetail(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<PopularDestinationDetailViewModel>>($"PopularDestination/GetDetail?Id={Id}");
            return data.Data;
        }
        
        public async Task<List<TopDestinationViewModel>> TopDestination()
        {
            var data = await _client.GetAsync<ResponseModel<List<TopDestinationViewModel>>>($"ClientDashboard/TopDestination");
            return data.Data;
        }
    }
}
