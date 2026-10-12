using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomFacilities;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomFacilities.Dto;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
using hotelBooking.Application.Features.HotelRoom.Queries.RoomFacilitiesList;

namespace hotelBooking.Application.Contracts.Persistence.HotelRoom
{
    public interface IHotelRoomFacilitiesRepository
    {
        void Create(HotelRoomFacilities model);
        void Update(HotelRoomFacilities model);
        Task AddUpdateBasedOnCondition(IEnumerable<HotelRoomFacilities> model);
        Task<List<HotelRoomFacilitiesDto>> GetList(RoomFacilitiesListQuery query);
        Task<HotelRoomFacilitiesPaginationDto> GetListAsync(GetHotelRoomFacilitiesQuery model);
    }
}
