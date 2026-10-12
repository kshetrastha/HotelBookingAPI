using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Application.Features.Package.Queries.PackageHotelList;
using hotelBooking.Domain.Entities.Package.DatabaseModel;

namespace hotelBooking.Application.Contracts.Persistence.Package;
public interface IPackageHotelRepository : IRepositoryBase<PackageHotel>
{
    Task<List<ParentDropdownModelWithSelection>> Dropdown(PackageHotelListQuery model);
}
