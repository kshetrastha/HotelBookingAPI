using Application.Interface;
using Application.Interface.SuperAdmin.Hotel;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.HotelAmenities;

namespace Application.Repository.SuperAdmin.Hotel.HotelAmenities
{
    public class HotelAmenitiesRepository : IHotelAmenitiesService
    {
        private readonly IClientService _client;

        public HotelAmenitiesRepository(IClientService client)
        {
            _client = client;
        }
        public async Task<ResponseModel<string>> AddOrUpdate(HotelAmenitiesCreateListModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>($"Hotel/HotelAmenities/Update", model);
            return data;
        }

        public async Task<List<HotelAmenitiesDetail>> Get(Guid HotelId)
        {
            var data = await _client.GetAsync<ResponseModel<List<HotelAmenitiesDetail>>>($"Hotel/HotelAmenities/GetList?HotelId={HotelId}");
            return data.Data;
        }
    }
}
