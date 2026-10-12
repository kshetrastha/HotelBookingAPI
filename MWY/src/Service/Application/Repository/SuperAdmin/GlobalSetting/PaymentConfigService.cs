using Application.Interface;
using Application.Interface.SuperAdmin.GlobalSetting;
using Application.Models.Common;
using Application.Models.SuperAdmin.GlobalSetting.PaymentConfig;

namespace Application.Repository.SuperAdmin.GlobalSetting
{
    public class PaymentConfigService : IPaymentConfigService
    {
        private readonly IClientService _client;

        public PaymentConfigService(IClientService client)
        {
            _client = client;
        }

        public async Task<PaymentConfigPaginationModel> GetList(PaymentConfigPaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<PaymentConfigPaginationModel>>("Setting/HotelPaymentConfig/GetList", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }

        public async Task<ResponseModel<string>> Create(PaymentConfigCreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Setting/HotelPaymentConfig/Create", model);
            return data;
        }

        public async Task<ResponseModel<string>> Update(PaymentConfigUpdateModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Setting/HotelPaymentConfig/Update", model);
            return data;
        }

        public async Task<SenangPayConfigDto> GetDetail(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<SenangPayConfigDto>>($"Setting/HotelPaymentConfig/Detail?Id={Id}");
            return data.Data;
        }
        
        public async Task<PaymentConfigUpdateModel> Detail(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<PaymentConfigUpdateModel>>($"Setting/HotelPaymentConfig/Detail?Id={Id}");
            return data.Data;
        }
    }
}
