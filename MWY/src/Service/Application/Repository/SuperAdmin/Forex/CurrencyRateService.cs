using Application.Interface;
using Application.Interface.SuperAdmin.Forex;
using Application.Models.Common;
using Application.Models.SuperAdmin.Forex;
using Microsoft.AspNetCore.Mvc;

namespace Application.Repository.SuperAdmin.Forex
{
    public class CurrencyRateService : ICurrencyRateService
    {
        private readonly IClientService _client;

        public CurrencyRateService(IClientService client)
        {
            _client = client;
        }

        public async Task<CurrencyRatePaginationModel> GetAll(CurrencyRatePaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<CurrencyRatePaginationModel>>($"CurrencyRate/GetList", model);
            return data.Data;
        }
        public async Task<ResponseModel<string>> Create(CurrencyRateDto model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>($"CurrencyRate/Create", model);
            return data;

        }
        public async Task<ResponseModel<string>> Update(UpdateCurrencyRateDto model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>($"CurrencyRate/Update", model);
            return data;

        }
        public async Task<CurrencyRateListModel> GetById(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<CurrencyRateListModel>>($"CurrencyRate/Detail?Id={Id}");
            return data.Data;
        }
    }
}
