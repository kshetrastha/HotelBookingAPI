using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.PackageMaster.Queries.VehicleTypeList.Dto;
using hotelBooking.Application.Features.PackageMaster.Queries.VehicleTypeList;
using hotelBooking.Domain.Entities.PackageMaster.DatabaseModel;
using hotelBooking.Domain.Entities.PackageMaster.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.PackageMaster;
public interface IVehicleTypeRepository : IRepositoryBase<VehicleType>
{
    Task<VehicleType> Detail(Guid Id);
    Task<VehicleTypeDto> DetailDto(Guid Id);
    Task<int> Delete(Guid Id);
    Task<VehicleTypePaginationDto> GetList(VehicleTypeListQuery model);
}
