using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.HotelRoom.HotelRoomAmenities;

namespace Application.Interface.SuperAdmin.HotelRoom
{
    public interface IHotelRoomAmenitiesService : ITransientService
    {
        Task<List<HotelRoomAmenitiesDto>> Get(Guid hotelRoomId);
        Task<ResponseModel<string>> AddOrUpdate(HotelRoomAmenitiesCreateListModel model);

    }
}
