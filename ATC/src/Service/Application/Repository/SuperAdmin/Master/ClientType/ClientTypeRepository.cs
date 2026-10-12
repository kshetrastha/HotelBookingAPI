using Application.Interface;
using Application.Interface.SuperAdmin.Master;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.ClientType;

namespace Application.Repository.SuperAdmin.Master.ClientType
{
    public class ClientTypeRepository : IClientTypeService
    {
        private readonly IClientService _client;

        public ClientTypeRepository(IClientService client)
        {
            _client = client;
        }

        public async Task<ResponseModel<string>> Create(ClientTypeCreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Master/ClientType/Create", model);
            return data;
        }

        public async Task<ResponseModel<string>> Delete(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Master/ClientType/Delete?Id={Id}");
            return data;
        }

        public async Task<ClientTypePaginationModel> GetAll(ClientTypePaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<ClientTypePaginationModel>>("Master/ClientType/GetList", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }

        public async Task<ClientTypeDto> GetDetail(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<ClientTypeDto>>($"Master/ClientType/GetDetail?Id={Id}");
            return data.Data;
        }

        public async Task<ResponseModel<string>> Update(ClientTypeUpdateModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Master/ClientType/Update", model);
            return data;
        }
    }
}
