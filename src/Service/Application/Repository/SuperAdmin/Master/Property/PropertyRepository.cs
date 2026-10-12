using Application.Interface;
using Application.Interface.SuperAdmin.Master;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.Property;

namespace Application.Repository.SuperAdmin.Master.Property
{
    public class PropertyRepository : IPropertyService
    {
        private readonly IClientService _client;
        public PropertyRepository(IClientService client)
        {
            _client = client;
        }

        public async Task<PropertyPaginationModel> GetAllProperty(PropertyPaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<PropertyPaginationModel>>("Master/Property/GetList", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }
        public async Task<ResponseModel<string>> Create(PropertyCreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Master/Property/Create", model);
            return data;
        }
        public async Task<PropertyDto> GetById(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<PropertyDto>>($"Master/Property/GetDetail?Id={Id}");
            return data.Data;
        }
        public async Task<ResponseModel<string>> Update(PropertyUpdateModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Master/Property/Update", model);
            return data;
        }
        public async Task<ResponseModel<string>> Delete(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Master/Property/Delete?Id={Id}");
            return data;    
        }
    }
}
