using Application.Interface;
using Application.Interface.SuperAdmin.Master;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.ContactType;

namespace Application.Repository.SuperAdmin.Master.ContactType
{
    public class ContactTypeRepository : IContactTypeService
    {
        private readonly IClientService _client;
        public ContactTypeRepository(IClientService client)
        {
            _client = client;
        }
        public async Task<ContactTypePaginationModel> GetAllContactType(ContactTypePaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<ContactTypePaginationModel>>("Master/ContectType/GetList", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        } 
        public async Task<ContactTypeDto> GetById(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<ContactTypeDto>>($"Master/ContectType/GetDetail?Id={Id}");
            return data.Data;
        }
        public async Task<ResponseModel<string>> Create(ContactTypeCreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Master/ContectType/Create", model);
            return data;
        }
        public async Task<ResponseModel<string>> Update(ContactTypeUpdateModel model)
        {
            try
            {
                var data = await _client.PutAsync<ResponseModel<string>>("Master/ContectType/Update", model);
                return data;
            }
            catch (Exception ex)
            {
                throw;
            }
       
        }
        public async Task<ResponseModel<string>> Delete(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Master/ContectType/Delete?Id={Id}");
            return data;    
        }

    }
}
