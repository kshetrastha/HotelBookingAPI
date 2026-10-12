using HotelBooking_Client.Interface.IpAPI;
using HotelBooking_Client.Models.IPAPI;
using Microsoft.Extensions.Caching.Memory;
using RestSharp;

namespace HotelBooking_Client.Repository.IpApi
{
    public class GeoLocationService : IGeoLocationService
    {
        private readonly RestClient _client;
        private readonly IMemoryCache _cache;
        private readonly ILogger<GeoLocationService> _logger;

        private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(24);

        public GeoLocationService(IMemoryCache cache, ILogger<GeoLocationService> logger)
        {
            var options = new RestClientOptions("http://ip-api.com")
            {
                MaxTimeout = 5000 // 5 seconds timeout
            };

            _client = new RestClient(options);
            _cache = cache;
            _logger = logger;
        }

        public async Task<IpApiResponse> GetLocationAsync(string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(ipAddress))
                return Failure(ipAddress);

            // Return from cache if exists
            string cacheKey = $"geo_{ipAddress}";
            if (_cache.TryGetValue(cacheKey, out IpApiResponse cached))
                return cached;

            try
            {
                var request = new RestRequest($"/json/{ipAddress}")
                    .AddQueryParameter("fields", "status,country,countryCode,regionName,city,timezone,isp,query");

                var result = await _client.GetAsync<IpApiResponse>(request);

                if (result?.Status == "success")
                {
                    _cache.Set(cacheKey, result, CacheDuration);
                    return result;
                }

                return Failure(ipAddress);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "GeoLocation lookup failed for IP: {IP}", ipAddress);
                return Failure(ipAddress);
            }
        }

        private static IpApiResponse Failure(string ip) =>
            new IpApiResponse { Status = "fail", Query = ip };
    }
}
