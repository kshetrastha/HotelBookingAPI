using Application.Interface;
using Application.Interface.SuperAdmin.Master;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.Common;
using Application.Models.SuperAdmin.Master.CancellationMaster;

namespace Application.Repository.SuperAdmin.Master.CancellationMaster
{
    public class CancellationPolicyRepository : ICancellationPolicyService
    {
        private readonly IClientService _client;
        public CancellationPolicyRepository(IClientService client)
        {
            _client = client;
        }

        public async Task<ResponseModel<string>> Create(CancellationPolicyCreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Master/CancellationPolicy/Create", model);
            return data;
        }

        public async Task<ResponseModel<string>> Delete(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Master/CancellationPolicy/Delete?Id={Id}");
            return data;
        }

        public async Task<CancellationPolicyPaginationModel> GetList(CancellationPolicyPaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<CancellationPolicyPaginationModel>>("Master/CancellationPolicy/GetList", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }

        public async Task<CancellationPolicyDto> GetById(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<CancellationPolicyDto>>($"Master/CancellationPolicy/GetDetail?Id={Id}");
            return data.Data;
        }

        public async Task<ResponseModel<string>> Update(CancellationPolicyUpdateModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Master/CancellationPolicy/Update", model);
            return data;
        }

        public async Task<ResponseModel<List<HotelDropdownModel>>> GetAll()
        {
            var data = await _client.GetAsync<ResponseModel<List<HotelDropdownModel>>>("Master/CancellationPolicy/GetAll");
            return data;
        }
    }
}
