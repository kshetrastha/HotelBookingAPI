using Application.Interface;
using Application.Interface.SuperAdmin.GlobalSetting;
using Application.Models.Common;
using Application.Models.SuperAdmin.GlobalSetting.GlobalConfig;

namespace Application.Repository.SuperAdmin.GlobalSetting
{
    public class GlobalSettingService : IGlobalSettingService
    {
        private readonly IClientService _client;

        public GlobalSettingService(IClientService client)
        {
            _client = client;
        }

        public async Task<ResponseModel<string>> Create(GlobalSettingDto model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>($"Setting/GlobalSetting/Create", model);
            return data;
        }

        public async Task<List<GlobalSettingDto>> GetAll()
        {
            var data = await _client.GetAsync<ResponseModel<List<GlobalSettingDto>>>($"Setting/GlobalSetting/GetAll");
            return data.Data;
        }
    }
}
