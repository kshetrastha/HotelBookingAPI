using hotelBooking.Domain.Entities.Cregis.DatabaseEntity;

namespace hotelBooking.Application.Contracts.Infrastructure.PaymentIntegrations
{
    public interface ICregisPaymentRepository
    {
        Task<CregisPaymentRequest> CreatePendingAsync(CregisPaymentRequest req, CancellationToken ct);
        Task<CregisPaymentRequest?> GetByOrderIdAsync(string orderId, CancellationToken ct);
        Task<CregisPaymentRequest?> GetLatestPendingByPaymentAddressAsync(string paymentAddress, CancellationToken ct);

        Task SaveAsync(CancellationToken ct);
        Task UpdateAsync(
      CregisPaymentRequest request,
      CancellationToken ct);
    }
}
