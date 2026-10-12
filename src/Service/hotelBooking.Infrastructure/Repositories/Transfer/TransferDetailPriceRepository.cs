using hotelBooking.Application.Contracts.Persistence.Transfer;
using hotelBooking.Domain.Entities.Transfer.DatabaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace hotelBooking.Infrastructure.Repositories.Transfer;
public class TransferDetailPriceRepository : RepositoryBase<TransferDetailPrice>, ITransferDetailPriceRepository
{
    public TransferDetailPriceRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
    {
    }

    public async Task<List<TransferDetailPrice>> List(Guid TransferDetailId)
    {
        return await FindByCondition(x => x.TransferDetailId == TransferDetailId, true)
            .Include(x => x.TransferPricePerService.Where(x => !x.IsDeleted)).ThenInclude(x => x.TransferVehicleType).ThenInclude(x => x.VehicleType)
            .Include(x => x.TransferSICPrice.Where(x => !x.IsDeleted)).ThenInclude(x => x.TransferVehicleType).ThenInclude(x => x.VehicleType)
            .Include(x => x.TransferPriceRange.Where(x => !x.IsDeleted)).ThenInclude(x => x.TransferVehicleType).ThenInclude(x => x.VehicleType).ToListAsync();
    }

    public async Task<TransferDetailPrice> Detail(Guid Id)
    {
        return await FindByCondition(x => x.Id == Id, true).Include(x => x.TransferPricePerService.Where(x => !x.IsDeleted))
            .Include(x => x.TransferSICPrice.Where(x => !x.IsDeleted))
            .Include(x => x.TransferPriceRange.Where(x => !x.IsDeleted)).FirstOrDefaultAsync();
    }
}
