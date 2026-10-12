using hotelBooking.Application.Contracts.Infrastructure.PaymentIntegrations;
using hotelBooking.Shared.CregisModels;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace hotelBooking.Infrastructure.Repositories.Cregis
{
    public sealed class CregisCheckoutGateway : ICregisCheckoutGateway
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };

        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public CregisCheckoutGateway(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _config = configuration;

            if (_httpClient.BaseAddress is null)
                _httpClient.BaseAddress = new Uri("https://t-yfdmahkf.cregis.io/");
        }

        #region Cregis USDT Deposit 
        public async Task<(string RequestJson, CregisPaymentResponse Result)> CreatePaymentOrderAsync(CheckoutRequest request, CancellationToken ct)
        {
            if (request is null) throw new ArgumentNullException(nameof(request));

            var apiKey = _config["CregisSetting:DepositAPIKey"]
                         ?? throw new InvalidOperationException("Missing config: CregisSetting:DepositAPIKey");

            var projectIdStr = _config["CregisSetting:DepositProjectID"]
                               ?? throw new InvalidOperationException("Missing config: CregisSetting:DepositProjectID");

            if (!long.TryParse(projectIdStr, out var projectId))
                throw new InvalidOperationException("Invalid config: CregisSetting:DepositProjectID");

            var validTime = _config.GetValue<int>("CregisSetting:DepositValidTime");
            var callbackUrl = _config["CregisSetting:DepositCallBack"]
                              ?? throw new InvalidOperationException("Missing config: CregisSetting:DepositCallBack");

            // If these are constant, move to config
            const string cancelUrl = "https://staking.vtabs.net/Deposit/Deposit";
            const string successUrl = "https://staking.vtabs.net/Deposit/Deposit";

            // Fill required fields (only if not already set)
            request.ProjectId = projectId;
            request.Nonce = string.IsNullOrWhiteSpace(request.Nonce) ? Guid.NewGuid().ToString("N")[..6] : request.Nonce;
            request.ValidTimeInMinutes = validTime;
            request.CallbackUrl = callbackUrl;
            request.CancelUrl = cancelUrl;
            request.SuccessUrl = successUrl;

            if (request.Timestamp <= 0)
                request.Timestamp = DateTimeOffset.Now.ToUnixTimeSeconds();

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", apiKey);

            // Build signing parameters (use the same names the API expects)
            var signParams = new Dictionary<string, object?>
            {
                ["cancel_url"] = cancelUrl,
                ["order_id"] = request.OrderId,
                ["order_amount"] = request.OrderAmount,
                ["nonce"] = request.Nonce,
                ["order_currency"] = request.OrderCurrency,
                ["pid"] = request.ProjectId,
                ["valid_time"] = request.ValidTimeInMinutes,
                ["payer_id"] = request.PayerId,
                ["success_url"] = successUrl,
                ["timestamp"] = request.Timestamp,
                ["callback_url"] = request.CallbackUrl
            };

            request.Sign = GenerateSign(signParams, apiKey);
            var requestJson = JsonSerializer.Serialize(request, JsonOptions);

            using var content = new StringContent(requestJson, Encoding.UTF8, "application/json");
            using var response = await _httpClient.PostAsync("api/v2/checkout", content, ct);

            var responseContent = await response.Content.ReadAsStringAsync(ct);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Cregis checkout failed. Status={(int)response.StatusCode} {response.ReasonPhrase}. Body={responseContent}");
            }

            var result = JsonSerializer.Deserialize<CregisPaymentResponse>(responseContent, JsonOptions)
                         ?? throw new InvalidOperationException("Cregis response could not be parsed.");

            // Filter payment tokens safely
            var targetTokens = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "USDT-BEP20" };

            if (result.Data?.PaymentInfo is not null)
            {
                result.Data.PaymentInfo = result.Data.PaymentInfo
                    .Where(p => p?.TokenName is not null && targetTokens.Contains(p.TokenName))
                    .ToList();
            }

            return (requestJson, result);
        }

        private static string GenerateSign(Dictionary<string, object?> parameters, string apiKey)
        {
            var filtered = parameters
                .Where(kvp => kvp.Key is not "sign"
                              && kvp.Value is not null
                              && !string.IsNullOrWhiteSpace(kvp.Value.ToString()))
                .OrderBy(kvp => kvp.Key, StringComparer.Ordinal)
                .Select(kvp => $"{kvp.Key}{kvp.Value}");

            var rawString = apiKey + string.Concat(filtered);

            using var md5 = MD5.Create();
            var hash = md5.ComputeHash(Encoding.UTF8.GetBytes(rawString));

            // fast lowercase hex
            return Convert.ToHexString(hash).ToLowerInvariant();
        }

        #endregion

        #region Cregis GVC Deposit
        public async Task<CregisAddressResponse> CreateAddressAsync(string chainId, string alias = null, CancellationToken ct = default)
        {
            try
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _config["CregisSetting:GVCTokenAPIKey"]);
                var request = new CregisAddressRequest
                {
                    Pid = Convert.ToInt64(_config["CregisSetting:GVCTokenPID"]),
                    ChainId = chainId,
                    CallbackUrl = _config["CregisSetting:GVCTokenCallBack"],
                    Alias = alias,
                    Nonce = Guid.NewGuid().ToString("N")[..6],
                    Timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
                };
                var parameters = new Dictionary<string, object?>
                {
                    { "pid", request.Pid },
                    { "chain_id", request.ChainId },
                    { "callback_url", request.CallbackUrl },
                    { "nonce", request.Nonce },
                    { "timestamp", request.Timestamp },
                    { "alias", request.Alias }
                };
                request.Sign = GenerateSign(parameters, _config["CregisSetting:GVCTokenAPIKey"]);
                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("api/v1/address/create", content, ct);
                var responseContent = await response.Content.ReadAsStringAsync(ct);
                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"Error: {response.StatusCode} - {responseContent}");
                }
                var result = JsonSerializer.Deserialize<CregisAddressResponse>(responseContent,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Address creation failed", ex);
            }
        }
        #endregion

    }

}
