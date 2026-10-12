using hotelBooking.Application.Contracts.Infrastructure.PaymentIntegrations;
using hotelBooking.Application.Contracts.Infrastructure.TravelPrologue;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Contracts.Persistence.MarketData;
using hotelBooking.Application.Features.Client.Command.CompleteBookingWithCregis;
using hotelBooking.Application.Features.Cregis.Command;
using hotelBooking.Domain.Entities.Cregis.DatabaseEntity;
using hotelBooking.Shared.Enumerations;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace hotelBooking.API.Controllers.Cregis
{
    [Route("api/[controller]")]
    [ApiController]
    public class CregisController : BaseController
    {
        private readonly IMediator _mediator;
        private readonly ICregisPaymentRepository _paymentRepository;
        private readonly IDexScreenerGateway _dexScreener;
        private readonly ICregisPaymentLogRepository _paymentLogRepository;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IRepositoryManager _repositoryManager;
        private readonly ITravelPrologueService _travelPrologueService;
        public CregisController(IMediator mediator, ICregisPaymentRepository paymentRepository, IDexScreenerGateway dexScreener, ICregisPaymentLogRepository paymentLogRepository, IHttpClientFactory httpClientFactory, IRepositoryManager repositoryManager, ITravelPrologueService travelPrologueService)
        {
            _mediator = mediator;
            _paymentRepository = paymentRepository;
            _dexScreener = dexScreener;
            _paymentLogRepository = paymentLogRepository;
            _httpClientFactory = httpClientFactory;
            _repositoryManager = repositoryManager;
            _travelPrologueService = travelPrologueService;
        }
        [HttpPost("GenerateAddress")]
        public async Task<IActionResult> GenerateAddress([FromBody] GenerateAddressCommand command)
        {
            return Ok(await _mediator.Send(command));
        }

        /// <summary>
        /// Cregis GVC token payment Callback
        /// </summary>
        /// <returns></returns>
        [HttpPost("DepositCallback")]
        public async Task<IActionResult> DepositCallback(CancellationToken ct)
        {
            bool isGvc = true;
            decimal? tokenRate = null;
            // Read raw body
            using var reader = new StreamReader(Request.Body);
            var rawBody = await reader.ReadToEndAsync(ct);
            if (string.IsNullOrWhiteSpace(rawBody))
            {
                return BadRequest("Empty payload.");

            }
            using var rootDoc = JsonDocument.Parse(rawBody);
            if (!TryGetCallbackData(rootDoc.RootElement, out var dataElement, out var dataDoc))
            {
                return BadRequest("Invalid callback structure.");
            }
            using (dataDoc)
            {
                var address = GetStringProperty(dataElement, "address", "payment_address");
                var orderId = GetStringProperty(dataElement, "order_id", "orderId");


                CregisPaymentRequest? request = null;
                if (!string.IsNullOrWhiteSpace(orderId))
                    request = await _paymentRepository.GetByOrderIdAsync(orderId, ct);
                if (request == null && !string.IsNullOrWhiteSpace(address))
                    request = await _paymentRepository.GetLatestPendingByPaymentAddressAsync(address, ct);

                if (request == null)
                    return Ok("success");
                // ✅ DexScreener call: optional, cached (5–10 min) and HttpClient timeout handled in DI
                if (isGvc)
                {
                    var tokenRateInfo = await _dexScreener.GetTokenPairAsync(ct);

                    if (tokenRateInfo != null &&
                        decimal.TryParse(tokenRateInfo.PriceUsd, out var rate) &&
                        rate > 0)
                    {
                        tokenRate = rate;
                    }
                }

                await LogCallbackAsync(request.Id, rawBody, request.BookingRef ?? "", ct);
                ApplyCallbackData(request, dataElement, true, tokenRate);
                const decimal tolerance = 0.80m;
                decimal difference = Math.Abs(request.RequestAmount - request.ReceivedAmount ?? 0);
                bool isAcceptable = difference <= tolerance;
                if (isAcceptable || (request.ReceivedAmount > request.RequestAmount))
                {
                    await _paymentRepository.UpdateAsync(request, ct);
                    await _paymentRepository.SaveAsync(ct);
                    UpdatePaymentStatus(request.BookingRef, PaymentStatusEnum.Paid);

                    /// post payment processing.
                    Guid.TryParse(request.BookingRef, out Guid BookingOrderId);

                    await _travelPrologueService.BookRoom(BookingOrderId);


                }
                else
                {
                    UpdatePaymentStatus(request.BookingRef, PaymentStatusEnum.Failed);

                }
            }
            return Ok("success");
        }
        /// <summary>
        /// Cregis CallBack USDT
        /// </summary>
        /// <param name="ct"></param>
        /// <returns></returns>

        [HttpPost("notify")]
        public async Task<IActionResult> PaymentNotify(CancellationToken ct)
        {
            using var reader = new StreamReader(Request.Body);
            var rawBody = await reader.ReadToEndAsync(ct);
            if (string.IsNullOrWhiteSpace(rawBody))
                return BadRequest("Empty payload.");

            using var rootDoc = JsonDocument.Parse(rawBody);
            if (!TryGetCallbackData(rootDoc.RootElement, out var dataElement, out var dataDoc))
                return BadRequest("Invalid callback structure.");

            using (dataDoc)
            {
                var orderId = GetStringProperty(dataElement, "order_id", "orderId");
                if (string.IsNullOrWhiteSpace(orderId))
                    return BadRequest("Missing order_id.");

                var request = await _paymentRepository.GetByOrderIdAsync(orderId, ct);
                if (request == null)
                    return Ok("success");
                await LogCallbackAsync(request.Id, rawBody, request.BookingRef ?? "", ct);
                ApplyCallbackData(request, dataElement);
                //if (request.ReceivedAmount >= request.RequestAmount)
                //    await TryProcessSuccessfulPaymentAsync(request, ct);

                const decimal tolerance = 0.90m;
                decimal difference = Math.Abs(request.RequestAmount - request.ReceivedAmount ?? 0);
                bool isAcceptable = difference <= tolerance;

                if (!request.ReceivedAmount.HasValue || request.ReceivedAmount.Value <= 0)
                {
                    await _paymentRepository.UpdateAsync(request, ct);
                    await _paymentRepository.SaveAsync(ct);
                }
                else if (isAcceptable || (request.ReceivedAmount > request.RequestAmount))
                {
                    await _paymentRepository.UpdateAsync(request, ct);
                    await _paymentRepository.SaveAsync(ct);

                    if (request.Status == CregisStatus.Paid || request.Status == CregisStatus.PaidPartial || request.Status == CregisStatus.PaidOver)
                    {
                        if (request.BookingSource == CregisBookingSource.TpHotel)
                        {
                            request.Status = CregisStatus.Paid;
                            UpdatePaymentStatus(request.BookingRef, PaymentStatusEnum.Paid);
                            Guid.TryParse(request.BookingRef, out Guid BookingOrderId);

                            await _travelPrologueService.BookRoom(BookingOrderId);
                        }
                        else if (request.BookingSource == CregisBookingSource.Hotel)
                        {
                            await Mediator.Send(new CompleteBookingWithCregisCommand()
                            {
                                OrderId = request.BookingRef,
                                PaymentSuccessfull = true,
                                transaction_id = request.PaymentAddress,
                                msg = $"Cregis Payment via {request.ChainType}"
                            });
                        }
                        else
                        {
                            if (request.BookingSource == CregisBookingSource.TpHotel)
                            {
                                UpdatePaymentStatus(request.BookingRef, PaymentStatusEnum.Failed);
                            }
                            else if (request.BookingSource == CregisBookingSource.Hotel)
                            {
                                await Mediator.Send(new CompleteBookingWithCregisCommand()
                                {
                                    OrderId = request.BookingRef,
                                    PaymentSuccessfull = false,
                                    transaction_id = request.PaymentAddress,
                                    msg = $"Cregis Payment via {request.ChainType} failed"
                                });
                            }

                        }
                    }

                }
                else
                {
                    if (request.BookingSource == CregisBookingSource.TpHotel)
                    {
                        UpdatePaymentStatus(request.BookingRef, PaymentStatusEnum.Failed);
                    }
                    else if (request.BookingSource == CregisBookingSource.Hotel)
                    {
                        await Mediator.Send(new CompleteBookingWithCregisCommand()
                        {
                            OrderId = request.BookingRef,
                            PaymentSuccessfull = false,
                            transaction_id = request.PaymentAddress,
                            msg = $"Cregis Payment via {request.ChainType} with {request.TxnId} failed"
                        });
                    }

                }

            }
            return Ok("success");
        }

        #region privatefunctions
        private static bool TryGetCallbackData(JsonElement root, out JsonElement dataElement, out JsonDocument? dataDoc)
        {
            dataDoc = null;
            if (!root.TryGetProperty("data", out var dataProperty))
            {
                dataElement = root;
                return root.ValueKind == JsonValueKind.Object;
            }

            if (dataProperty.ValueKind == JsonValueKind.Object)
            {
                dataElement = dataProperty;
                return true;
            }

            if (dataProperty.ValueKind == JsonValueKind.String)
            {
                var inner = dataProperty.GetString();
                if (string.IsNullOrWhiteSpace(inner))
                {
                    dataElement = default;
                    return false;
                }

                dataDoc = JsonDocument.Parse(inner);
                dataElement = dataDoc.RootElement;
                return dataElement.ValueKind == JsonValueKind.Object;
            }

            dataElement = default;
            return false;
        }

        private static string? GetStringProperty(JsonElement element, params string[] names)
        {
            foreach (var name in names)
            {
                if (element.TryGetProperty(name, out var value))
                {
                    if (value.ValueKind == JsonValueKind.String)
                        return value.GetString();
                    if (value.ValueKind == JsonValueKind.Number)
                        return value.GetRawText();
                }
            }

            return null;
        }

        private static void CancelBooking(string bookingRef)
        {

        }
        private async Task LogCallbackAsync(Guid requestId, string rawBody, string bookingRef, CancellationToken ct)
        {
            await _paymentLogRepository.AddAsync(new CregisPaymentLog
            {
                RequestId = requestId,
                LogType = CregisLogType.Callback,
                ResponseJson = rawBody,
                Note = "Cregis callback received.",
                BookingRef = bookingRef
            }, ct);

            await _paymentLogRepository.SaveAsync(ct);
        }
        private static void ApplyCallbackData(CregisPaymentRequest request, JsonElement dataElement, bool IsGVC = false, decimal? tokenRate = null)
        {
            request.UpdatedDateUtc = DateTime.Now;

            if (IsGVC)
            {
                var fvcStatus = ParseFvcBepDepositStatus(dataElement);
                if (fvcStatus.HasValue)
                    request.Status = (CregisStatus)fvcStatus.Value; // or request.DepositStatus = fvcStatus.Value;

            }
            else
            {
                var status = ParseStatus(dataElement, "status", "trade_status", "order_status");
                if (status.HasValue)
                    request.Status = status.Value;
            }
            var amount = GetDecimalProperty(dataElement, "amount", "paid_amount", "pay_amount", "receive_amount");
            if (IsGVC)
            {
                if (amount.HasValue)
                    request.ReceivedAmount = (tokenRate * amount);
                //request.ReceivedAmount = 869.80m;
            }
            else
            {
                if (amount.HasValue)
                    request.ReceivedAmount = amount.Value;
            }


            var currency = GetStringProperty(dataElement, "currency", "paid_currency", "pay_currency", "receive_currency", "token_symbol");
            if (!string.IsNullOrWhiteSpace(currency))
                request.ReceivedCurrency = currency;

            var txnId = GetStringProperty(dataElement, "txn_id", "transaction_id", "txid", "tx_id", "hash");
            if (!string.IsNullOrWhiteSpace(txnId))
                request.TxnId = txnId;

            var tokenRates = GetDecimalProperty(dataElement, "token_rate", "price_usd", "token_rate_usd");
            if (tokenRates.HasValue)
                request.TokenRate = tokenRates.Value;
        }
        private static bool TryGetInt(JsonElement element, out int value, params string[] names)
        {
            foreach (var name in names)
            {
                if (!element.TryGetProperty(name, out var prop))
                    continue;

                if (prop.ValueKind == JsonValueKind.Number && prop.TryGetInt32(out value))
                    return true;

                if (prop.ValueKind == JsonValueKind.String && int.TryParse(prop.GetString(), out value))
                    return true;
            }

            value = default;
            return false;
        }

        private static CregisStatus? ParseFvcBepDepositStatus(JsonElement dataElement)
        {
            if (!TryGetInt(dataElement, out var s, "status"))
                return null;

            return s switch
            {
                1 => CregisStatus.Paid,
                2 => CregisStatus.Failed,
                _ => null
            };
        }

        private static CregisStatus? ParseStatus(JsonElement element, params string[] names)
        {
            foreach (var name in names)
            {
                if (!element.TryGetProperty(name, out var value))
                    continue;

                if (value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var statusCode))
                    return Enum.IsDefined(typeof(CregisStatus), statusCode) ? (CregisStatus)statusCode : null;

                if (value.ValueKind == JsonValueKind.String)
                {
                    var text = value.GetString()?.Trim();
                    if (string.IsNullOrWhiteSpace(text))
                        return null;

                    if (int.TryParse(text, out var parsedCode))
                        return Enum.IsDefined(typeof(CregisStatus), parsedCode) ? (CregisStatus)parsedCode : null;

                    return text.ToLowerInvariant() switch
                    {
                        "paid" or "success" or "completed" or "complete" or "confirmed" => CregisStatus.Paid,
                        "partial" or "paid_partial" => CregisStatus.PaidPartial,
                        "over" or "paid_over" => CregisStatus.PaidOver,
                        "expired" => CregisStatus.Expired,
                        "failed" or "error" => CregisStatus.Failed,
                        _ => null
                    };
                }
            }

            return null;
        }
        private static decimal? GetDecimalProperty(JsonElement element, params string[] names)
        {
            foreach (var name in names)
            {
                if (!element.TryGetProperty(name, out var value))
                    continue;

                if (value.ValueKind == JsonValueKind.Number && value.TryGetDecimal(out var number))
                    return number;

                if (value.ValueKind == JsonValueKind.String
                    && decimal.TryParse(value.GetString(), out var parsed))
                    return parsed;
            }

            return null;
        }

        private async void UpdatePaymentStatus(string bookingRef, PaymentStatusEnum status)
        {
            Guid.TryParse(bookingRef, out Guid BookingOrderId);
            var order = _repositoryManager.bookingOrderRepository.FindById(BookingOrderId);
            if (order != null)
            {
                order.PaymentStatus = (int)status;
                if (status == PaymentStatusEnum.Paid)
                    order.PaymentDate = DateTime.UtcNow;
                await _repositoryManager.bookingOrderRepository.UpdateAsync(order);
            }
        }

        #endregion


        #region test CallBacks
        [HttpPost("test-deposit-callback")]
        public async Task<IActionResult> TestDepositCallback(string address, CancellationToken ct = default)
        {
            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var url = $"{baseUrl}/api/Cregis/DepositCallback";
            var numbers = Enumerable.Range(1, 1).ToList();
            List<string> paymentAddresses = new List<string>();
            //Purchase Logic 
            foreach (var number in numbers)
            {

                var Txid = Guid.NewGuid().ToString().Replace("-", "").Substring(0, 16);
                var payload = new
                {
                    cid = 1446895446482944L,
                    pid = 1437824468819968L,
                    txid = Txid,
                    amount = "23700",
                    status = "1",
                    address = $"{address}",
                    chain_id = "2510",
                    currency = "GVC-BEP20",
                    token_id = "0xe1443170fab91fba2c535b3f78935d6fce55348adsasdasd",
                    block_time = "1766229782",
                    block_height = "72303734",
                    timestamp = 1766229793113L,
                    nonce = "e2pBsl",
                    sign = "94952dcddd2b781a4a6f20d5d8bdc9c2"
                };

                var body = payload;
                Thread.Sleep(3000);
                var client = _httpClientFactory.CreateClient();
                // Make timeout longer for test calls
                client.Timeout = TimeSpan.FromMinutes(5);
                // Build absolute URL to your own app (works locally + prod)
                var res = await client.PostAsJsonAsync(url, body, ct);
                var text = await res.Content.ReadAsStringAsync(ct);
            }
            return Ok(new
            {
                called = url,
                statusCode = 200,
                status = 200,
                responseBody = "text"
            });

        }

        [HttpPost("test-deposit-callback-address")]
        public async Task<IActionResult> TestDepositCallback(string paymentAddress, string OrderId, bool isGvc = false, CancellationToken ct = default)
        {
            var Txid = Guid.NewGuid().ToString().Replace("-", "").Substring(0, 16);

            var payload = new
            {

                pid = 1448017358127104,
                data = "{\"cregis_id\":\"po1449942120923136\",\"order_id\":\"1448203\",\"receive_amount\":\"294\",\"receive_currency\":\"USDT\",\"pay_amount\":\"295\",\"pay_currency\":\"USDT\",\"order_amount\":\"294\",\"order_currency\":\"USD\",\"exchange_rate\":\"1\",\"payment_address\":\"" + paymentAddress + "\",\"created_time\":1769948878086,\"transact_time\":1769949196968,\"valid_time\":60,\"status\":\"paid\",\"payer_id\":\"1030\",\"tx_id\":\"0xcece9fe3f4aeaf0b152293366decf1be12e3b00641b8c1e350e0c4806e82b486\"}",
                sign = "2bd2ec0f9583bd28c52375c21e1493e0",
                nonce = "WRJ2tE",
                timestamp = 1769949196994,
                event_name = "order",
                event_type = "paid"

            };

            // If TryGetCallbackData expects { data: {...} }:
            // var body = new { data = payload };
            var body = payload;

            var client = _httpClientFactory.CreateClient();
            // Make timeout longer for test calls
            client.Timeout = TimeSpan.FromSeconds(30);
            // Build absolute URL to your own app (works locally + prod)
            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var url = $"{baseUrl}/api/Cregis/notify";

            var res = await client.PostAsJsonAsync(url, body, ct);
            var text = await res.Content.ReadAsStringAsync(ct);

            return Ok(new
            {
                called = url,
                statusCode = (int)res.StatusCode,
                status = res.StatusCode.ToString(),
                responseBody = text
            });
        }
        #endregion
    }
}
