using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.GlobalSetting.HotelSupplierSetting;
using Application.Models.SuperAdmin.Tenant;

namespace Application.Interface.SuperAdmin.Tenants
{
    public interface ITenantService : ITransientService
    {
        Task<List<TenantDto>> GetAllAsync();
        Task<TenantDto> GetById(Guid id);
        Task<ResponseModel<TenantDto>> CreateUpdate(TenantDto model);
        Task<ResponseModel<string>> ChangeStatus(ToggleStatusModel model);
    }
}
