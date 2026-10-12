using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.Property;
namespace Application.Interface.SuperAdmin.Master
{
    public interface IPropertyService : ITransientService
    {
        Task<PropertyPaginationModel> GetAllProperty(PropertyPaginationModel model);
        Task<ResponseModel<string>> Create(PropertyCreateModel model);
        Task<ResponseModel<string>> Update(PropertyUpdateModel model);
        Task<PropertyDto> GetById(Guid Id);
        Task<ResponseModel<string>> Delete(Guid Id);
    }
}
