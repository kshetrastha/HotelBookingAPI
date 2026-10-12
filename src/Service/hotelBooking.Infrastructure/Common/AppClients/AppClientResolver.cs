using hotelBooking.Application.Common.Caching;
using hotelBooking.Domain.Entities.Tenant.DatabaseEntity;
using hotelBooking.Infrastructure.Persistence.Configuration;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Shared.Enumerations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace hotelBooking.Infrastructure.Common.AppClients
{
    public class AppClientResolver
    {
        private readonly RepositoryContext _dbContext;
        private readonly ICacheService _cacheService;
        private string CacheKey => $"Db_Tenants";

        public AppClientResolver(ICacheService cacheService, RepositoryContext dbContext)
        {
            _cacheService = cacheService;
            _dbContext = dbContext;
        }

        public async Task<Tenants>? Resolve(string? origin)
        {
            var cacheRequest = await _cacheService.GetAsync<List<Tenants>?>(CacheKey);
            if (cacheRequest == null || cacheRequest.Count == 0)
            {
                cacheRequest = await _dbContext.Tenants.AsNoTracking().Where(a => a.IsActive).ToListAsync(); ;
                await _cacheService.SetAsync(CacheKey, cacheRequest, TimeSpan.FromDays(1));
            }
            var client = cacheRequest?.FirstOrDefault(x =>
                    x.Key == origin);
            if (client != null)
            {
                return client;
            }
            return new();
        }
    }
}
