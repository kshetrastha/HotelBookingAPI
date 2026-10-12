using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Application.Features.Master.Queries.GetRoomAmenitiesList;
using hotelBooking.Application.Features.Master.Queries.GetRoomAmenitiesList.Dto;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using hotelBooking.Application.Features.Master.Queries.GetRoomAmenitiesDetail;
using hotelBooking.Application.Features.Master.Command.DeleteRoomAmenities;

namespace hotelBooking.Application.Contracts.Persistence.Master
{
    public interface IRoomAmenitiesRepository
    {
        void Create(RoomAmenities model);
        void Update(RoomAmenities model);
        Task<int> Delete(DeleteRoomAmenitiesCommand command);
        Task<RoomAmenitiesDto> GetDetails(GetRoomAmenitiesDetailQuery query);
        Task<RoomAmenitiesPaginationDto> GetListAsync(GetRoomAmenitiesListQuery model);
    }
}
