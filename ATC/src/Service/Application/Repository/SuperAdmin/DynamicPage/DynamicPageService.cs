using Application.Interface;
using Application.Interface.SuperAdmin.DynamicPage;
using Application.Models.Common;
using Application.Models.SuperAdmin.DynamiPage;

namespace Application.Repository.SuperAdmin.DynamicPage
{
    public class DynamicPageService : IDynamicPageService
    {
        private readonly IClientService _client;

        public DynamicPageService(IClientService client)
        {
            _client = client;
        }

        public async Task<List<DynamicPageDto>> GetAll()
        {
            var data = await _client.GetAsync<ResponseModel<List<DynamicPageDto>>>($"DynamiPage/GetAll");
            return data.Data;
        }

        public async Task<ResponseModel<string>> Update(DynamicPageDto model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>($"DynamiPage/Update", model);
            return data;
        }

        public async Task<ResponseModel<DynamicPageDto>> Detail(Enum.DynamicPage settingType)
        {
            var data = await _client.GetAsync<ResponseModel<DynamicPageDto>>($"DynamiPage/Detail?SettingType={settingType}");
            return data;
        }
    }
}
