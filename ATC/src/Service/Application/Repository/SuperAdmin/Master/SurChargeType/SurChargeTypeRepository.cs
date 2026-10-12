using Application.Interface;
using Application.Interface.SuperAdmin.Master;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.SurChargeType;

namespace Application.Repository.SuperAdmin.Master.SurChargeType
{
    public class SurChargeTypeRepository : ISurChargeTypeService
    {
        private readonly IClientService _client;
        public SurChargeTypeRepository(IClientService client)
        {
            _client = client;
        }
        public async Task<SurChargeTypePaginationModel> GetAll(SurChargeTypePaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<SurChargeTypePaginationModel>>("Master/SurChargeType/GetAll", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }
        public async Task<ResponseModel<string>> Create(SurChargeTypeCreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Master/SurChargeType/Create", model);
            return data;
        }
        public async Task<SurChargeTypeDto> GetDetail(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<SurChargeTypeDto>>($"Master/SurChargeType/GetDetails?Id={Id}");
            return data.Data;
        }
        public async Task<ResponseModel<string>> Update(SurChargeTypeUpdateModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Master/SurChargeType/Update", model);
            return data;
        }
        public async Task<ResponseModel<string>> Delete(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Master/SurChargeType/Delete?Id={Id}");
            return data;
        }

    }
}
