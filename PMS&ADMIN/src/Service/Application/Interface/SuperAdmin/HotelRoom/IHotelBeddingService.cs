using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.HotelRoom.HotelBedding;

namespace Application.Interface.SuperAdmin.HotelRoom
{
    public interface IHotelBeddingService : ITransientService
    {
        Task<List<HotelBeddingDetail>> Get(Guid hotelRoomTypeId, Guid HotelId);
        Task<ResponseModel<string>> AddOrUpdate(HotelBeddingCreateListModel model);
    }
}
