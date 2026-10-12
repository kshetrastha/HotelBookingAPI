using HotelBooking_Client.Interface.PaymentIntegration;
using HotelBooking_Client.Models.Payment.SenangPayModels;
using Microsoft.Extensions.Options;
using RestSharp.Authenticators;
using RestSharp;
using HotelBooking_Client.Configuration.ConfigModels;
using RestSharp.Serializers.NewtonsoftJson;
using System.Text;
using System.Security.Cryptography;
using System.Web;

namespace HotelBooking_Client.Repository.PaymentIntegration
{
    public class SenangPayService : ISenangPayService
    {
        private readonly SenangPay _options;
        protected IRestClient Client;
        public SenangPayService(IOptions<SenangPay> options)
        {
            _options = options.Value;
            var Authenticator = new HttpBasicAuthenticator(_options.MerchantId, _options.Password);
            var Options = new RestClientOptions(_options.URL)
            {
                Authenticator = Authenticator,
                ThrowOnAnyError = true,
            };
            Client = new RestClient(Options, configureSerialization: s => s.UseNewtonsoftJson());
        }

        public async Task<SenangPayResponseModel> CreatePayment(CreateSenangPayModel model)
        {
            var request = new RestRequest(_options.MerchantId).AddJsonBody(model);
            var response = await Client.PostAsync<SenangPayResponseModel>(request);
            return response;
        }

        public async Task<string> GetPaymentURL(CreateSenangPayModel model)
        {
            return $"{_options.URL}{_options.MerchantId}";
        }

        public async Task<string> GetHash(CreateSenangPayModel model)
        {
            string decodedDetail = HttpUtility.UrlDecode(model.detail);
            string decodedAmount = HttpUtility.UrlDecode(model.amount);
            string decodedOrderId = HttpUtility.UrlDecode(model.order_id);
            string message = _options.SecretKey + decodedDetail + decodedAmount + decodedOrderId;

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
    }
}
