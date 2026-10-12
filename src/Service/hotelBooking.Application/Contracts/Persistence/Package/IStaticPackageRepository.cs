using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Package.Queries.ClientStaticPackageDetail;
using hotelBooking.Application.Features.Package.Queries.ClientStaticPackageList;
using hotelBooking.Application.Features.Package.Queries.DestinationDropdown;
using hotelBooking.Application.Features.Package.Queries.StaticPackageList;
using hotelBooking.Application.Features.Package.Queries.StaticPackageList.Dto;
using hotelBooking.Domain.Entities.Package.DatabaseModel;
using hotelBooking.Domain.Entities.Package.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.Package;
public interface IStaticPackageRepository : IRepositoryBase<StaticDetail>
{
    Task<StaticPackageDto> Detail(Guid Id);
    Task<StaticPackagePaginationDto> GetList(StaticPackageListQuery request);
    Task<List<DestinationDropdownModel>> GetDestination(DestinationDropdownQuery request);
    Task<object> GetList(ClientStaticPackageListQuery request);
    Task<ClientStaticPackageDetailModel> ClientDetail(ClientStaticPackageDetailQuery req);
}
