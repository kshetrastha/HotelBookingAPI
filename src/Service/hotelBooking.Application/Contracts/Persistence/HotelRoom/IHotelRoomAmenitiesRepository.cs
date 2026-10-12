using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomAmenities;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomAmenities.Dto;
using hotelBooking.Application.Features.HotelRoom.Queries.RoomAmenitiesList;
using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.HotelRoom
{
    public interface IHotelRoomAmenitiesRepository
    {
        void Create(HotelRoomAmenities model);
        void Update(HotelRoomAmenities model);
        Task AddUpdateBasedOnCondition(IEnumerable<HotelRoomAmenities> model);
        Task<List<HotelRoomAmenitiesDto>> GetList(RoomAmenitiesListQuery query);
        Task<HotelRoomAmenitiesPaginationDto> GetListAsync(GetHotelRoomAmenitiesQuery model);
    }
}
