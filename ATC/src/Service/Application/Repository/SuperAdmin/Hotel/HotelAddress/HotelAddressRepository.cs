using Application.Interface;
using Application.Interface.SuperAdmin.Hotel;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.HotelAddress;

namespace Application.Repository.SuperAdmin.Hotel.HotelAddress
{
    public class HotelAddressRepository : IHotelAddressService
    {
        private readonly IClientService _client;

        public HotelAddressRepository(IClientService client)
        {
            _client = client;
        }

        public async Task<HotelAddressDetailModel> Get(Guid HotelId)
        {
            var model = new HotelAddressDetailModel();
            var data = await _client.GetAsync<ResponseModel<List<HotelAddressDetailModel>>>($"Hotel/HotelAddress/GetList?HotelId={HotelId}");
            if (data.Succeeded && data.Data.Any())
                model = data.Data.FirstOrDefault();
            return model;
        }

        public async Task<ResponseModel<string>> Create(HotelAddressAPICreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>($"Hotel/HotelAddress/Create", model);
            return data;
        }

        public async Task<ResponseModel<string>> Update(HotelAddressAPIUpdateModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>($"Hotel/HotelAddress/Update", model);
            return data;
        }
    }
}
