using hotelBooking.Application.Common.Caching;
using hotelBooking.Application.Contracts.Persistence.Setting;
using hotelBooking.Domain.Entities.Tenant.DatabaseEntity;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Infrastructure.Repositories.Setting
{
    // Infrastructure/Persistence/Repositories/TenantRepository.cs
    public class TenantRepository : ITenantRepository
    {
        private readonly RepositoryContext _context;
        private readonly ICacheService _cacheService;
        private string CacheKey => $"Db_Tenants";
        public TenantRepository(RepositoryContext context, ICacheService cacheService)
        {
            _context = context;
            _cacheService = cacheService;
        }

        public async Task<Tenants> CreateAsync(Tenants tenant, CancellationToken cancellationToken = default)
        {
            await _context.Tenants.AddAsync(tenant, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            await RefreshCache();
            return tenant;
        }

        public async Task<Tenants> UpdateAsync(Tenants tenant, CancellationToken cancellationToken = default)
        {
            _context.Tenants.Update(tenant);
            await _context.SaveChangesAsync(cancellationToken);
            await RefreshCache();

            return tenant;
        }

        public async Task<Tenants?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            // AsNoTracking = no change-tracking overhead for read-only fetch
            return await _context.Tenants
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        }

        public async Task<List<Tenants>> GetListAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Tenants
                .AsNoTracking()
                .OrderBy(t => t.Name)
                .ToListAsync(cancellationToken);
        }

        public async Task RefreshCache()
        {
            var cacheRequest = await _context.Tenants.AsNoTracking().Where(a => a.IsActive).ToListAsync(); ;
            await _cacheService.SetAsync(CacheKey, cacheRequest, TimeSpan.FromDays(1));
        }
    }
}
