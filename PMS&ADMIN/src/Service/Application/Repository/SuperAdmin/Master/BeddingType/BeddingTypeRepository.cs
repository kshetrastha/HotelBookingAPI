using Application.Interface;
using Application.Interface.SuperAdmin.Master;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.BeddingType;

namespace Application.Repository.SuperAdmin.Master.BeddingType
{
    public class BeddingTypeRepository : IBeddingTypeService
    {
        private readonly IClientService _client;
        public BeddingTypeRepository(IClientService client)
        {
            _client = client;
        }

        public async Task<ResponseModel<string>> Create(BeddingTypeCreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Master/BeddingType/Create", model);
            return data;
        }

        public async Task<ResponseModel<string>> Delete(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Master/BeddingType/Delete?Id={Id}");
            return data;
        }

        public async Task<BeddingTypePaginationModel> GetAll(BeddingTypePaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<BeddingTypePaginationModel>>("Master/BeddingType/GetList", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }

        public async Task<BeddingTypeDto> GetById(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<BeddingTypeDto>>($"Master/BeddingType/GetDetail?Id={Id}");
            return data.Data;
        }

        public async Task<ResponseModel<string>> Update(BeddingTypeUpdateModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Master/BeddingType/Update", model);
            return data;
        }
    }
}
