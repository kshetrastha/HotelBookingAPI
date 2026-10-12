using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Tenant.DatabaseEntity;

namespace hotelBooking.Application.Contracts.Persistence.Setting
{  
    public interface ITenantRepository
    {
        Task<Tenants> CreateAsync(Tenants tenant, CancellationToken cancellationToken = default);
        Task<Tenants> UpdateAsync(Tenants tenant, CancellationToken cancellationToken = default);
        Task<Tenants?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<List<Tenants>> GetListAsync(CancellationToken cancellationToken = default);
    }
}
