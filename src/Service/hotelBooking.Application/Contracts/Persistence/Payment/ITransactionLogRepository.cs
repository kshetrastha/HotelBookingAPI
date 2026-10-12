using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Payment.DatabaseModel;

namespace hotelBooking.Application.Contracts.Persistence.Payment
{
    public interface ITransactionLogRepository : IRepositoryBase<TransactionLog>
    {

    }
}
