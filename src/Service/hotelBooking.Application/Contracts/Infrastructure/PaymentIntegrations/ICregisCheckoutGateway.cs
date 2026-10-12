using hotelBooking.Shared.CregisModels;

namespace hotelBooking.Application.Contracts.Infrastructure.PaymentIntegrations
{
    public interface ICregisCheckoutGateway
    {
        //Cregis deposit
        Task<(string RequestJson, CregisPaymentResponse Result)> CreatePaymentOrderAsync(CheckoutRequest checkout, CancellationToken ct);
        //Cregis GVC Deposit
        Task<CregisAddressResponse> CreateAddressAsync(string chainId, string alias = null, CancellationToken ct = default);


    }
}
