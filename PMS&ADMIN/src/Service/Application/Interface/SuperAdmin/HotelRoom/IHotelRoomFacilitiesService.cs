using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.HotelRoom.HotelRoomFacilities;

namespace Application.Interface.SuperAdmin.HotelRoom
{
    public interface IHotelRoomFacilitiesService : ITransientService
    {
        Task<List<HotelRoomFacilitiesDto>> Get(Guid hotelRoomTypeId);
        Task<ResponseModel<string>> AddOrUpdate(HotelRoomFacilitiesCreateListModel model);
    }
}
