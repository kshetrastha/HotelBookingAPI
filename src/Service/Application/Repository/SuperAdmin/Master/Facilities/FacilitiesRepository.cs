using Application.Interface;
using Application.Interface.SuperAdmin.Master;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.Facilities;

namespace Application.Repository.SuperAdmin.Master.Facilities
{
    public class FacilitiesRepository : IFacilitiesService
    {
        private readonly IClientService _client;
        public FacilitiesRepository(IClientService client)
        {
            _client = client;
        }

        public async Task<ResponseModel<string>> Create(FacilitiesCreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Master/Facilities/Create", model);
            return data;
        }

        public async Task<ResponseModel<string>> Delete(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Master/Facilities/Delete?Id={Id}");
            return data;
        }

        public async Task<FacilitiesPaginationModel> GetAll(FacilitiesPaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<FacilitiesPaginationModel>>("Master/Facilities/GetList", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }

        public async Task<FacilitiesDto> GetDetail(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<FacilitiesDto>>($"Master/Facilities/GetDetail?Id={Id}");
            return data.Data;
        }

        public async Task<ResponseModel<string>> Update(FacilitiesUpdateModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Master/Facilities/Update", model);
            return data;
        }
    }
}
