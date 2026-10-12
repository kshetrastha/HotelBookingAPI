using System.Globalization;

namespace hotelBooking.Application.Common.Caching
{
    public interface ICacheKeyService
    {
        public string GetCacheKey(string name,string Id, bool includeId = true);
    }
}
