using HotelBooking_Client.Interface;
using HotelBooking_Client.Interface.DynamicPage;
using HotelBooking_Client.Models.Common;
using HotelBooking_Client.Models.DynamicPage;

namespace HotelBooking_Client.Repository.DynamicPage
{
    public class DynamicPageService : IDynamicPageService
    {
        private readonly IClientService _client;

        public DynamicPageService(IClientService client)
        {
            _client = client;
        }

        public async Task<ResponseModel<DynamicPageDto>> Detail(Enum.DynamicPage settingType)
        {
            var data = await _client.GetAsync<ResponseModel<DynamicPageDto>>($"DynamiPage/Detail?SettingType={settingType}");
            return data;
        }
    }
}
