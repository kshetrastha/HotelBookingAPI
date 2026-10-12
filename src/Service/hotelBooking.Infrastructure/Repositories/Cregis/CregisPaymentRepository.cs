using hotelBooking.Application.Contracts.Infrastructure.PaymentIntegrations;
using hotelBooking.Domain.Entities.Cregis.DatabaseEntity;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Shared.Enumerations;
using MailKit.Search;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Infrastructure.Repositories.Cregis
{
    internal class CregisPaymentRepository : ICregisPaymentRepository
    {
        private readonly RepositoryContext _db;
        public CregisPaymentRepository(RepositoryContext db)
        {
            _db = db;
        }

        public async Task<CregisPaymentRequest> CreatePendingAsync(CregisPaymentRequest req, CancellationToken ct)
        {
            if (req == null) throw new ArgumentNullException(nameof(req));
            if (string.IsNullOrWhiteSpace(req.OrderId))
                throw new InvalidOperationException("OrderId is required.");
            // Normalize order id (optional)
            req.OrderId = req.OrderId.Trim();

            // Let the caller decide Status, but ensure at least Pending
            if (req.Status == 0)
                req.Status = CregisStatus.Pending;

            req.RequestDateUtc = req.RequestDateUtc == default ? DateTime.Now : req.RequestDateUtc;

            _db.CregisPaymentRequest.Add(req);

            // Save now so RequestId is generated and usable for items/logs
            await _db.SaveChangesAsync(ct);

            return req;
        }

        public Task<CregisPaymentRequest?> GetByOrderIdAsync(string orderId, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(orderId))
                return Task.FromResult<CregisPaymentRequest?>(null);

            orderId = orderId.Trim();

            return _db.CregisPaymentRequest
                .FirstOrDefaultAsync(x => x.OrderId == orderId, ct);
        }
        public async Task<CregisPaymentRequest?> GetLatestPendingByPaymentAddressAsync(string paymentAddress, CancellationToken ct)
        {
            try
            {
                var result = await _db.CregisPaymentRequest.Where(x => x.PaymentAddress == paymentAddress
                 && x.OrderCurrency == "GVC"
                 && x.Status == CregisStatus.Pending)
        .OrderByDescending(x => x.CreatedDate)
        .FirstOrDefaultAsync(ct);

                return result;

            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public Task SaveAsync(CancellationToken ct)
        {
            return _db.SaveChangesAsync(ct);
        }
        public Task UpdateAsync(
      CregisPaymentRequest request,
      CancellationToken ct)
        {
            _db.CregisPaymentRequest.Update(request);
            return Task.CompletedTask;
        }

    }
}
