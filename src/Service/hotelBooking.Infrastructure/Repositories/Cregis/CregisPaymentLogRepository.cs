using hotelBooking.Application.Contracts.Infrastructure.PaymentIntegrations;
using hotelBooking.Domain.Entities.Cregis.DatabaseEntity;
using hotelBooking.Infrastructure.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Infrastructure.Repositories.Cregis
{
    public sealed class CregisPaymentLogRepository : ICregisPaymentLogRepository
    {
        private readonly RepositoryContext _db;

        public CregisPaymentLogRepository(RepositoryContext db)
        {
            _db = db;
        }

        public async Task AddAsync(CregisPaymentLog log, CancellationToken ct)
        {
            if (log == null)
                throw new ArgumentNullException(nameof(log));

            await _db.CregisPaymentLog.AddAsync(log, ct);
        }

        public Task SaveAsync(CancellationToken ct)
        {
            return _db.SaveChangesAsync(ct);
        }

        public Task UpdateAsync(CregisPaymentLog log, CancellationToken ct)
        {
            _db.CregisPaymentLog.Update(log);
            return Task.CompletedTask;
        }
    }
}
