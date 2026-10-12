using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.ContactPerson;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Interface.SuperAdmin.Hotel
{
    public interface IContactPersonService : ITransientService
    {
        Task<ContactPersonPaginationModel> GetList(ContactPersonPaginationModel model);
        Task<List<SelectListItem>> GetDropdown();
        Task<ResponseModel<string>> Create(ContactPersonCreateModel model);
        Task<ResponseModel<string>> Update(ContactPersonUpdateModel model);
        Task<ContactPersonUpdateModel> GetDetail(Guid ContactPersonId);
        Task<ResponseModel<string>> Delete(Guid Id);   
    }
}
