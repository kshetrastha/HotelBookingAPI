using hotelBooking.Application.Contracts.Persistence.MarketData;
using hotelBooking.Shared.DexScreenerModel;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace hotelBooking.Infrastructure.Repositories.MarketData
{
    public sealed class DexScreenerGateway : IDexScreenerGateway
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;

        public DexScreenerGateway(HttpClient httpClient, IMemoryCache cache)
        {
            _httpClient = httpClient;
            _cache = cache;
            if (_httpClient.BaseAddress is null)
                _httpClient.BaseAddress = new Uri("https://api.dexscreener.com/");
            _httpClient.Timeout = TimeSpan.FromSeconds(15);
        }

        public async Task<DexPairDto?> GetTokenPairAsync(string chainId, string tokenAddress, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(chainId))
                throw new ArgumentException("ChainId is required.", nameof(chainId));

            if (string.IsNullOrWhiteSpace(tokenAddress))
                throw new ArgumentException("Token address is required.", nameof(tokenAddress));

            var requestUri = $"token-pairs/v1/{chainId}/{tokenAddress}";
            using var response = await _httpClient.GetAsync(requestUri, ct);

            response.EnsureSuccessStatusCode();

            var payload = await response.Content.ReadAsStringAsync(ct);
            var pairs = JsonSerializer.Deserialize<List<DexPairDto>>(payload, JsonOptions);

            return pairs?.FirstOrDefault();
        }

        public async Task<DexPairDto?> GetTokenPairAsync(CancellationToken ct)
        {
            const string chainId = "bsc";
            const string tokenAddress = "0xe1443170fab91fba2c535b3f78935d6fce55348d";
            var cacheKey = $"dexscreener:pairs:{chainId}:{tokenAddress}";

            // 1️⃣ Try live call
            try
            {
                var requestUri = $"token-pairs/v1/{chainId}/{tokenAddress}";
                using var response = await _httpClient.GetAsync(requestUri, ct);
                response.EnsureSuccessStatusCode();

                var payload = await response.Content.ReadAsStringAsync(ct);
                var pairs = JsonSerializer.Deserialize<List<DexPairDto>>(payload, JsonOptions);
                var result = pairs?.FirstOrDefault();

                if (result != null)
                {
                    // Cache 5–10 minutes (jitter)
                    var ttl = TimeSpan.FromMinutes(Random.Shared.Next(5, 11));
                    _cache.Set(cacheKey, result, ttl);
                }

                return result;
            }
            catch (Exception ex) when (
                ex is HttpRequestException ||
                ex is TaskCanceledException)
            {
                // 2️⃣ Fallback to cache
                if (_cache.TryGetValue(cacheKey, out DexPairDto? cached))
                    return cached;

                // 3️⃣ Nothing cached
                return null;
            }
        }


        //public async Task<DexPairDto?> GetTokenPairAsync(CancellationToken ct)
        //{
        //    const string chainId = "bsc";
        //    const string tokenAddress = "0xe1443170fab91fba2c535b3f78935d6fce55348d";

        //    var cacheKey = $"dexscreener:pairs:{chainId}:{tokenAddress}";

        //    if (_cache.TryGetValue(cacheKey, out DexPairDto? cached))
        //        return cached;

        //    var requestUri = $"token-pairs/v1/{chainId}/{tokenAddress}";
        //    using var response = await _httpClient.GetAsync(requestUri, ct);

        //    response.EnsureSuccessStatusCode();

        //    var payload = await response.Content.ReadAsStringAsync(ct);
        //    var pairs = JsonSerializer.Deserialize<List<DexPairDto>>(payload, JsonOptions);
        //    var result = pairs?.FirstOrDefault();

        //    // Cache 5–10 minutes (random jitter)
        //    var ttlMinutes = Random.Shared.Next(5, 11); // 5..10
        //    _cache.Set(cacheKey, result, new MemoryCacheEntryOptions
        //    {
        //        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(ttlMinutes)
        //    });

        //    return result;
        //}
        //public async Task<DexPairDto?> GetTokenPairAsync(CancellationToken ct)
        //{
        //    string chainId = "bsc";
        //    string tokenAddress = "0xe1443170fab91fba2c535b3f78935d6fce55348d";
        //    if (string.IsNullOrWhiteSpace(chainId))
        //        throw new ArgumentException("ChainId is required.", nameof(chainId));

        //    if (string.IsNullOrWhiteSpace(tokenAddress))
        //        throw new ArgumentException("Token address is required.", nameof(tokenAddress));

        //    var requestUri = $"token-pairs/v1/{chainId}/{tokenAddress}";
        //    using var response = await _httpClient.GetAsync(requestUri, ct);

        //    response.EnsureSuccessStatusCode();

        //    var payload = await response.Content.ReadAsStringAsync(ct);
        //    var pairs = JsonSerializer.Deserialize<List<DexPairDto>>(payload, JsonOptions);

        //    return pairs?.FirstOrDefault();
        //}
    }

}
