using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.ClientType;

namespace Application.Interface.SuperAdmin.Master
{
    public interface IClientTypeService : ITransientService
    {
        Task<ClientTypePaginationModel> GetAll(ClientTypePaginationModel model);
        Task<ResponseModel<string>> Create(ClientTypeCreateModel model);
        Task<ResponseModel<string>> Update(ClientTypeUpdateModel model);
        Task<ClientTypeDto> GetDetail(Guid Id);
        Task<ResponseModel<string>> Delete(Guid Id);
    }
}
