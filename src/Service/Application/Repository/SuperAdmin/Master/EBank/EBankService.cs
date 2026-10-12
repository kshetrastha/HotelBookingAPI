using Application.Interface;
using Application.Interface.SuperAdmin.Master;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.EBank;

namespace Application.Repository.SuperAdmin.Master.EBank
{
    public class EBankService : IEBankService
    {
        private readonly IClientService _client;
        public EBankService(IClientService client)
        {
            _client = client;
        }

        public async Task<ResponseModel<string>> Create(EBankCreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Master/EBank/Create", model);
            return data;
        }

        public async Task<ResponseModel<string>> Delete(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Master/EBank/Delete?Id={Id}");
            return data;
        }

        public async Task<EBankPaginationModel> GetAll(EBankPaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<EBankPaginationModel>>("Master/EBank/GetList", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }

        public async Task<EBankDto> GetDetail(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<EBankDto>>($"Master/EBank/GetDetail?Id={Id}");
            return data.Data;
        }

        public async Task<ResponseModel<string>> Update(EBankUpdateModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Master/EBank/Update", model);
            return data;
        }
    }
}
