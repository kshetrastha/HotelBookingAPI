using System.Text.Json.Serialization;

namespace hotelBooking.Shared.CregisModels
{
    public class CregisAddressRequest
    {
        [JsonPropertyName("pid")]
        public long Pid { get; set; }

        [JsonPropertyName("chain_id")]
        public string ChainId { get; set; }

        [JsonPropertyName("callback_url")]
        public string CallbackUrl { get; set; }

        [JsonPropertyName("alias")]
        public string Alias { get; set; }

        [JsonPropertyName("nonce")]
        public string Nonce { get; set; }

        [JsonPropertyName("timestamp")]
        public long Timestamp { get; set; }

        [JsonPropertyName("sign")]
        public string Sign { get; set; }
    }
}
