using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Transfer.DatabaseModel;

namespace hotelBooking.Application.Contracts.Persistence.Transfer;
public interface ITransferCancellationRepository : IRepositoryBase<TransferCancellation>
{

}
