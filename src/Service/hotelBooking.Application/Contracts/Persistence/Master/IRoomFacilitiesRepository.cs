using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Application.Features.Master.Queries.GetRoomFacilitiesList;
using hotelBooking.Application.Features.Master.Queries.GetRoomFacilitiesList.Dto;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using hotelBooking.Application.Features.Master.Queries.GetRoomFacilitiesDetail;
using hotelBooking.Application.Features.Master.Command.DeleteRoomFacilities;

namespace hotelBooking.Application.Contracts.Persistence.Master
{
    public interface IRoomFacilitiesRepository
    {
        void Create(RoomFacilities model);
        void Update(RoomFacilities model);
        Task<RoomFacilitiesDto> GetDetails(GetRoomFacilitiesDetailQuery query);
        Task<int> Delete(DeleteRoomFacilitiesCommand command);
        Task<RoomFacilitiesPaginationDto> GetListAsync(GetRoomFacilitiesListQuery model);
    }
}
