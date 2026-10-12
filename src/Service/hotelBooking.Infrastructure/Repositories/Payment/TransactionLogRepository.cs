using hotelBooking.Application.Contracts.Persistence.Payment;
using hotelBooking.Domain.Entities.Payment.DatabaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;

namespace hotelBooking.Infrastructure.Repositories.Payment
{
    public class TransactionLogRepository : RepositoryBase<TransactionLog>, ITransactionLogRepository
    {
        public TransactionLogRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
        }
    }
}
