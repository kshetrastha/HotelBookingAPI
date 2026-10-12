using System.Text.Json.Serialization;

namespace hotelBooking.Shared.PaymentModel.SenangPayModels
{
    public class PayoutRequestModel
    {
        public string hash { get; set; }
        public string timestamp { get; set; }
        public string callback_url { get; set; }
        public string order_id { get; set; }
        public List<SenangBankingDetail> data { get; set; }
    }
    public class SenangBankingDetail
    {
        public string Name { get; set; }
        public string Email { get; set; }
        [JsonPropertyName("Bank Name")]
        public string BankName { get; set; }
        [JsonPropertyName("eBanker Code")]
        public string eBankerCode { get; set; }
        [JsonPropertyName("Account Number")]
        public string AccountNumber { get; set; }
        [JsonPropertyName("Account Type")]
        public string AccountType { get; set; }
        public string Amount { get; set; }
    }
}
