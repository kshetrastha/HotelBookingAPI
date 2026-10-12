using Application.Interface;
using Application.Interface.SuperAdmin.Hotel;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.PopularLandmark;

namespace Application.Repository.SuperAdmin.Hotel.PopularLandmark
{
    public class PopularLandmarkRepository : IPopularLandmarkService
    {
        private readonly IClientService _client;

        public PopularLandmarkRepository(IClientService client)
        {
            _client = client;
        }

        public async Task<ResponseModel<string>> Add(PopularLandmarkDto model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>($"Hotel/PopularLandmark/Create", model);
            return data;
        }

        public async Task<ResponseModel<string>> Update(PopularLandmarkDto model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>($"Hotel/PopularLandmark/Update", model);
            return data;
        }

        public async Task<List<PopularLandmarkDto>> GetList(Guid HotelId)
        {
            var data = await _client.GetAsync<ResponseModel<List<PopularLandmarkDto>>>($"Hotel/PopularLandmark/GetList?HotelId={HotelId}");
            return data.Data;
        }

    }
}
