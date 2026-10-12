using hotelBooking.Application.Contracts.Infrastructure.PaymentIntegrations;
using hotelBooking.Shared.ConfigurationModels;
using hotelBooking.Shared.PaymentModel.SenangPayModels;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace hotelBooking.Infrastructure.Infrastructure.PaymentIntegrations
{
    public class SenangPayService : ISenangPayService
    {
        private readonly SenangPay _options;

        public SenangPayService(IOptions<SenangPay> options)
        {
            _options = options.Value;
        }

        public async Task<string> GetPaymentURL(CreateSenangPayModel model)
        {
            return $"{_options.URL}payment/{_options.MerchantId}";
        }
        public string MerchantId()
        {
            return _options.MerchantId;
        }

        public string PayoutURL()
        {
            return $"https://api.senangpay.my/payout_api";
            //return $"{_options.URL}payout_api";
        }

        public async Task<string> GetHash(CreateSenangPayModel model)
        {
            string decodedDetail = HttpUtility.UrlDecode(model.detail);
            string decodedAmount = HttpUtility.UrlDecode(model.amount);
            string decodedOrderId = HttpUtility.UrlDecode(model.order_id);
            string decodedSplitPayment = HttpUtility.UrlDecode(model.split_settlement);
            string message = _options.SecretKey + decodedDetail + decodedAmount + decodedOrderId;
            if (!string.IsNullOrWhiteSpace(model.split_settlement))
            {
                message += model.split_settlement;
            }
            return await HashString(message);
        }

        public async Task<string> HashString(string message)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(_options.SecretKey);

            byte[] messageBytes = Encoding.UTF8.GetBytes(message);

            using (var hmacsha256 = new HMACSHA256(keyBytes))
            {
                byte[] hashBytes = hmacsha256.ComputeHash(messageBytes);

                StringBuilder hashString = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    hashString.Append(b.ToString("x2"));
                }

                return hashString.ToString();
            }
        }

        public async Task<string> Payout(PayoutRequestModel model)
        {
            var message = $"{_options.SecretKey}{_options.MerchantId}{model.timestamp}";
            var hashedString = await HashString(message);
            return hashedString;
        }
    }
}
