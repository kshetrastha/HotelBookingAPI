using Application.Interface;
using Application.Interface.SuperAdmin.Hotel;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.HotelFacilities;

namespace Application.Repository.SuperAdmin.Hotel.HotelFacilities
{
    public class HotelFacilitiesRepository : IHotelFacilitiesService
    {
        private readonly IClientService _client;

        public HotelFacilitiesRepository(IClientService client)
        {
            _client = client;
        }

        public async Task<ResponseModel<string>> AddOrUpdate(HotelFacilitiesCreateListModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>($"Hotel/HotelFacilities/Update", model);
            return data;
        }

        public async Task<List<HotelFacilitiesDetail>> Get(Guid HotelId)
        {
            var data = await _client.GetAsync<ResponseModel<List<HotelFacilitiesDetail>>>($"Hotel/HotelFacilities/GetList?HotelId={HotelId}");
            return data.Data;
        }
    }
}
