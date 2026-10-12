using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Package.DatabaseModel;

namespace hotelBooking.Application.Contracts.Persistence.Package;
public interface IPackageCancellationRepository : IRepositoryBase<PackageCancellation>
{
}
