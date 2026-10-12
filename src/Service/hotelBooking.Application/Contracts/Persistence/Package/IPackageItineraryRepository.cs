using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Package.DatabaseModel;
using hotelBooking.Domain.Entities.Package.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.Package;
public interface IPackageItineraryRepository : IRepositoryBase<PackageItinerary>
{
    Task<PackageItineraryDto> Detail(Guid Id);
}
