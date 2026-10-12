using Application.Interface;
using Application.Interface.SuperAdmin.GlobalSetting;
using Application.Models.Common;
using Application.Models.SuperAdmin.GlobalSetting.HotelCommission;

namespace Application.Repository.SuperAdmin.GlobalSetting
{
    public class HotelCommissionService : IHotelCommissionService
    {
        private readonly IClientService _client;

        public HotelCommissionService(IClientService client)
        {
            _client = client;
        }

        public async Task<ResponseModel<string>> Create(HotelCommissionModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>($"Setting/HotelCommission/Create", model);
            return data;
        }

        public async Task<List<HotelCommissionModel>> GetAll(string? Keyword)
        {
            var data = await _client.GetAsync<ResponseModel<List<HotelCommissionModel>>>($"Setting/HotelCommission/GetAll?Keyword={Keyword}");
            return data.Data;
        }
    }
}
