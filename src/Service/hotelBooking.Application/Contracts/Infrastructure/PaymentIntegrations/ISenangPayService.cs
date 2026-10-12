using hotelBooking.Shared.PaymentModel.SenangPayModels;

namespace hotelBooking.Application.Contracts.Infrastructure.PaymentIntegrations
{
    public interface ISenangPayService
    {
        Task<string> GetPaymentURL(CreateSenangPayModel model);
        string MerchantId();
        string PayoutURL();
        Task<string> GetHash(CreateSenangPayModel model);
        Task<string> Payout(PayoutRequestModel model);
    }
}
