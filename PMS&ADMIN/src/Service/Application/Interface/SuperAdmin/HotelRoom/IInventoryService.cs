using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.HotelRoom.HotelRoomAttribute;
using Application.Models.SuperAdmin.HotelRoom.HotelRoomInventory;

namespace Application.Interface.SuperAdmin.HotelRoom
{
    public interface IInventoryService : ITransientService
    {
        Task<List<InventoryDto>> Get(Guid hotelId);
        Task<InventoryDto> GetDetail(Guid Id);
        Task<ResponseModel<string>> UpdateDetail(InventoryDto model);
        Task<ResponseModel<string>> Update(List<InventoryBasicUpdateModel> model);
        Task<List<InventoryDtoForRate>> GetListForRate(Guid hotelId,Guid ratePlanId, Guid RoomTypeId);
        Task<ResponseModel<string>> DeleteConfiguration(Guid Id);
        Task<ResponseModel<string>> DeleteInclusion(Guid Id);
        Task<List<HotelRoomAttributeDto>> GetAttributeDetails(Guid Id);
        Task<ResponseModel<string>> SaveHotelRoomAttribute(HotelRoomAttributeCreateModal model);

    }
}
