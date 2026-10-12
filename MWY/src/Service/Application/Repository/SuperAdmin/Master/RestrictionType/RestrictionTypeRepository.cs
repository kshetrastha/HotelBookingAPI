using Application.Interface;
using Application.Interface.SuperAdmin.Master;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.RestrictionType;

namespace Application.Repository.SuperAdmin.Master.RestrictionType
{
    public class RestrictionTypeRepository : IRestrictionTypeService
    {
        private readonly IClientService _client;
        public RestrictionTypeRepository(IClientService client)
        {
            _client = client;
        }

        public async Task<RestrictionTypePaginationModel> GetAllRestrictionType(RestrictionTypePaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<RestrictionTypePaginationModel>>("Master/RestrictionType/GetList", model);
            if (data.Succeeded)
                return data.Data;
            return model;
        }
        public async Task<ResponseModel<string>> Create(RestrictionTypeCreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Master/RestrictionType/Create", model);
            return data;
        }
        public async Task<ResponseModel<RestrictionTypeDto>>GetDetail(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<RestrictionTypeDto>>($"Master/RestrictionType/GetDetail?Id={Id}");
            return data;    
        }
        public async Task<ResponseModel<string>> Update(RestrictionTypeUpdateModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Master/RestrictionType/Update", model);
            return data;    
        }
        public async Task<ResponseModel<string>> Delete(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Master/RestrictionType/Delete?Id={Id}");
            return data;    
        }
    }
}
