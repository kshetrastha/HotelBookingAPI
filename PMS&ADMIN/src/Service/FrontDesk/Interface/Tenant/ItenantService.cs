using FrontDesk.Interface.Common;
using FrontDesk.Models.Tenant;

namespace FrontDesk.Interface.Tebabt
{
    public interface ITenantService : ITransientService
    {
        Task<List<TenantDto>> GetAllAsync();

    }
}
