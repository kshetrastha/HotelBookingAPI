using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace hotelBooking.Shared.CregisModels
{
    public class CregisPaymentResponse
    {
        [JsonPropertyName("code")]
        public string Code { get; set; }

        [JsonPropertyName("msg")]
        public string Msg { get; set; }

        [JsonPropertyName("data")]
        public CregisPaymentData Data { get; set; }
    }
    public class CregisPaymentData
    {
        [JsonPropertyName("cregis_id")]
        public string CregisId { get; set; }

        [JsonPropertyName("checkout_url")]
        public string CheckoutUrl { get; set; }

        [JsonPropertyName("merchant_name")]
        public string? MerchantName { get; set; }

        [JsonPropertyName("merchant_logo_url")]
        public string? MerchantLogoUrl { get; set; }

        [JsonPropertyName("order_amount")]
        public string OrderAmount { get; set; }

        [JsonPropertyName("order_currency")]
        public string OrderCurrency { get; set; }

        [JsonPropertyName("created_time")]
        public long CreatedTime { get; set; }

        [JsonPropertyName("expire_time")]
        public long ExpireTime { get; set; }

        [JsonPropertyName("payment_info")]
        public List<PaymentInfo> PaymentInfo { get; set; }
    }
    public class PaymentInfo
    {
        [JsonPropertyName("payment_address")]
        public string PaymentAddress { get; set; }

        [JsonPropertyName("token_symbol")]
        public string TokenSymbol { get; set; }

        [JsonPropertyName("blockchain")]
        public string Blockchain { get; set; }

        [JsonPropertyName("token_name")]
        public string TokenName { get; set; }

        [JsonPropertyName("logo_url")]
        public string LogoUrl { get; set; }

        [JsonPropertyName("token_decimals")]
        public int TokenDecimals { get; set; }

        [JsonPropertyName("receive_amount")]
        public string ReceiveAmount { get; set; }

        [JsonPropertyName("receive_currency")]
        public string ReceiveCurrency { get; set; }

        [JsonPropertyName("exchange_rate")]
        public string ExchangeRate { get; set; }

        [JsonPropertyName("asset_logo")]
        public string AssetLogo { get; set; }
    }
    public class CheckoutRequest
    {
        [JsonPropertyName("pid")]
        public long ProjectId { get; set; }

        [JsonPropertyName("nonce")]
        public string Nonce { get; set; }

        [JsonPropertyName("timestamp")]
        public long Timestamp { get; set; }

        [JsonPropertyName("sign")]
        public string Sign { get; set; }

        [JsonPropertyName("order_id")]
        public string OrderId { get; set; }

        [JsonPropertyName("order_amount")]
        public string OrderAmount { get; set; }

        [JsonPropertyName("order_currency")]
        public string OrderCurrency { get; set; }



        [JsonPropertyName("payer_id")]
        public string PayerId { get; set; }



        [JsonPropertyName("callback_url")]
        public string? CallbackUrl { get; set; }


        [JsonPropertyName("valid_time")]
        public int ValidTimeInMinutes { get; set; }

        [JsonPropertyName("success_url")]
        public string SuccessUrl { get; set; }

        [JsonPropertyName("cancel_url")]
        public string CancelUrl { get; set; }
    }

   
    
}
