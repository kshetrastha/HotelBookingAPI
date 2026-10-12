using Application.Interface;
using Application.Interface.SuperAdmin.Hotel;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.Common;
using Application.Models.SuperAdmin.Hotel.ContactPerson;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Reflection;

namespace Application.Repository.SuperAdmin.Hotel.ContactPerson
{
    public class ContactPersonRepository : IContactPersonService
    {
        private readonly IClientService _client;

        public ContactPersonRepository(IClientService client)
        {
            _client = client;
        }

        public async Task<ResponseModel<string>> Create(ContactPersonCreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>($"Hotel/ContactPerson/Create", model);
            return data;
        }

        public async Task<ResponseModel<string>> Update(ContactPersonUpdateModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>($"Hotel/ContactPerson/Update", model);
            return data;
        }

        public async Task<ContactPersonUpdateModel> GetDetail(Guid ContactPersonId)
        {
            var data = await _client.GetAsync<ResponseModel<ContactPersonUpdateModel>>($"Hotel/ContactPerson/GetDetail?ContactPersonId={ContactPersonId}");
            return data.Data;
        }

        public async Task<List<SelectListItem>> GetDropdown()
        {
            var data = await _client.GetAsync<ResponseModel<List<HotelDropdownModel>>>("Master/ContectType/GetAll");
            var selectedListItem = data.Data.Select(x => new SelectListItem() { Value = x.Id.ToString(), Text = x.Name.ToString() }).ToList();
            selectedListItem.Insert(0, new SelectListItem() { Value = new Guid().ToString(), Text = "Select Contact Type" });
            return selectedListItem;
        }

        public async Task<ContactPersonPaginationModel> GetList(ContactPersonPaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<ContactPersonPaginationModel>>($"Hotel/ContactPerson/GetList", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }
        public async Task<ResponseModel<string>> Delete(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Hotel/ContactPerson/Delete?Id={Id}");
            return data;
        }
    }
}
