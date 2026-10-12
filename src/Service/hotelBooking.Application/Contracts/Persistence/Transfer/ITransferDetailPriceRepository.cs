using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Transfer.DatabaseModel;

namespace hotelBooking.Application.Contracts.Persistence.Transfer;
public interface ITransferDetailPriceRepository : IRepositoryBase<TransferDetailPrice>
{
    Task<TransferDetailPrice> Detail(Guid Id);
    Task<List<TransferDetailPrice>> List(Guid TransferDetailId);
}
