using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.ContactType;

namespace Application.Interface.SuperAdmin.Master
{
    public interface IContactTypeService : ITransientService
    {
        Task<ContactTypePaginationModel> GetAllContactType(ContactTypePaginationModel model);
        Task<ResponseModel<string>> Create(ContactTypeCreateModel model);
        Task<ResponseModel<string>> Update(ContactTypeUpdateModel model);
        Task<ResponseModel<string>> Delete(Guid Id);
        Task<ContactTypeDto> GetById(Guid Id);
    }
}
