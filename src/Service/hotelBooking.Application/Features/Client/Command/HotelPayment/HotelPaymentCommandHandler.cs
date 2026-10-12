using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.PaymentIntegrations;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using hotelBooking.Shared.PaymentModel.SenangPayModels;
using MediatR;
using System.Text;
using System.Text.Json;

namespace hotelBooking.Application.Features.Client.Command.HotelPayment
{
    public class HotelPaymentCommandHandler : IRequestHandler<HotelPaymentCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly ISenangPayService _senangPayService;

        public HotelPaymentCommandHandler(IRepositoryManager repository, ISenangPayService senangPayService)
        {
            _repository = repository;
            _senangPayService = senangPayService;
        }

        public async Task<ResponseModel<string>> Handle(HotelPaymentCommand request, CancellationToken cancellationToken)
        {

            var transaction = _repository.hotelTranscationRepository.FindByCondition(x => x.BookingDetailId == request.BookingDetailId, true).FirstOrDefault();
            var hotelBankDetail = await _repository.hotelPaymentConfigRepository.GetDetail(transaction.HotelDetailsId);
            var amount = GetAmount(transaction.HotelAmount);
            if (hotelBankDetail != null && transaction != null)
            {
                string timeStamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();

                var model = new PayoutRequestModel()
                {
                    order_id = transaction.BookingNumber,
                    timestamp = timeStamp,
                    data = new List<SenangBankingDetail>()
                    {
                        new SenangBankingDetail()
                        {
                            Name = hotelBankDetail.Name,
                            Email = hotelBankDetail.Email,
                            BankName = hotelBankDetail.BankName,
                            AccountNumber = hotelBankDetail.AccountNumber,
                            AccountType = hotelBankDetail.AccountType,
                            eBankerCode = hotelBankDetail.eBankerCode,
                            Amount = amount.ToString(),
                        }
                    }
                };
                model.hash = await _senangPayService.Payout(model);
                var response = await Sendrequest(model);

                // Logging Responses
                transaction.Request = JsonSerializer.Serialize(model);
                transaction.Response = JsonSerializer.Serialize(response);
                transaction.Message = response?.msg;

                transaction.PaymentStatus = (response != null && response.Status == 1) ? PaymentStatusEnum.Paid : PaymentStatusEnum.Failed;
                _repository.hotelTranscationRepository.Update(transaction);
                await _repository.SaveAsync();
                return new ResponseModel<string>()
                {
                    Succeeded = true,
                    Message = transaction.PaymentStatus == PaymentStatusEnum.Failed ? "Failed to pay hotel.": "Amount paid to hotel successfully."
                };
            }
            else
            {
                return new ResponseModel<string>()
                {
                    Succeeded = false,
                    Message = "Hotel payment configuration or booking detail not found"
                };
            }
        }
        public async Task<PayoutResponseModel?> Sendrequest(PayoutRequestModel model)
        {
            PayoutResponseModel? data = new();
            var url = _senangPayService.PayoutURL();
            var merchantId = _senangPayService.MerchantId();
            string basicAuth = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{merchantId}:{string.Empty}"));
            var body = JsonSerializer.Serialize(model);
            using (HttpClient client = new HttpClient())
            {
                var request = new HttpRequestMessage(HttpMethod.Post, url);
                request.Headers.Add("Authorization", $"Basic {basicAuth}");
                request.Content = new StringContent(body, null, "application/json");
                var response = await client.SendAsync(request);
                var senangResponse = await response.Content.ReadAsStringAsync();
                data = JsonSerializer.Deserialize<PayoutResponseModel>(senangResponse);
                if (data.Status == 0 && string.IsNullOrWhiteSpace(data.msg))
                {
                    var error = JsonSerializer.Deserialize<PayoutErrorResponseModel>(senangResponse);
                    if (!string.IsNullOrWhiteSpace(error.error))
                        data.msg = error.error;
                }
            }
            return data;
        }

        public decimal GetAmount(decimal Amount)
        {
            if (Amount < 143)
            {
                return Amount - 1;
            }
            else
            {
                var charge = Amount * (decimal)(0.7 / 100);
                return Amount - charge;
            }
        }
    }
}
