using hotelBooking.Application.Common.Caching;

namespace hotelBooking.Infrastructure.Common.Caching
{
    public class CacheKeyService : ICacheKeyService
    {
        public string GetCacheKey(string name, string Id, bool includeId = true)
        {
            string toAddId = includeId ? Id : "GLOBAL";
            return $"{toAddId}-{name}";
        }
    }
}
