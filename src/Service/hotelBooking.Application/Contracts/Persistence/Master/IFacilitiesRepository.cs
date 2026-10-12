using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Application.Features.Master.Queries.GetMasterFacilitiesList;
using hotelBooking.Application.Features.Master.Queries.GetMasterFacilitiesList.Dto;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using hotelBooking.Application.Features.Master.Queries.GetMasterFacilitiesDetail;
using hotelBooking.Application.Features.Master.Command.DeleteBoardBasis;
using hotelBooking.Application.Features.Master.Command.DeleteMasterFacilities;

namespace hotelBooking.Application.Contracts.Persistence.Master
{
    public interface IFacilitiesRepository
    {
        void Create(Facilities model);
        void Update(Facilities model);
        Task<FacilitiesDto> GetDetails(GetMasterFacilitiesDetailQuery query);
        Task<int> Delete(DeleteMasterFacilitiesCommand command);
        Task<FacilitiesPaginationDto> GetListAsync(GetMasterFacilitiesListQuery model);
    }
}
