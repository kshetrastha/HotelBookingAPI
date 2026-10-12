using hotelBooking.Domain.Entities.Cregis.DatabaseEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Contracts.Infrastructure.PaymentIntegrations
{
    public interface ICregisPaymentLogRepository
    {
        Task AddAsync(CregisPaymentLog log, CancellationToken ct);
        Task UpdateAsync(CregisPaymentLog log, CancellationToken ct);

        Task SaveAsync(CancellationToken ct);
    }
}
