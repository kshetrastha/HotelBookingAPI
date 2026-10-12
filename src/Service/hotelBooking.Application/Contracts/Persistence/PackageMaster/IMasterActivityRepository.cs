using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.PackageMaster.Queries.ActivityList;
using hotelBooking.Application.Features.PackageMaster.Queries.ActivityList.Dto;
using hotelBooking.Domain.Entities.PackageMaster.DatabaseModel;
using hotelBooking.Domain.Entities.PackageMaster.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.PackageMaster;
public interface IMasterActivityRepository : IRepositoryBase<MasterActivity>
{
    Task<MasterActivityDto> Detail(Guid Id);
    Task<int> Delete(Guid Id);
    Task<ActivitiesPaginationDto> GetList(ActivityListQuery model);
}
