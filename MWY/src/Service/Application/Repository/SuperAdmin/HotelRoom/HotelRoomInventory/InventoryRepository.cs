using Application.Interface;
using Application.Interface.SuperAdmin.HotelRoom;
using Application.Models.Common;
using Application.Models.SuperAdmin.HotelRoom.HotelRoomAttribute;
using Application.Models.SuperAdmin.HotelRoom.HotelRoomInventory;
using System.Reflection;

namespace Application.Repository.SuperAdmin.HotelRoom.HotelRoomInventory
{
    public class InventoryRepository : IInventoryService
    {
        private readonly IClientService _client;

        public InventoryRepository(IClientService client)
        {
            _client = client;
        }

        public async Task<List<InventoryDto>> Get(Guid hotelId)
        {
            var data = await _client.GetAsync<ResponseModel<List<InventoryDto>>>($"Hotel/Inventory/GetList?HotelId={hotelId}");
            return data.Data;
        }

        public async Task<InventoryDto> GetDetail(Guid id)
        {
            var data = await _client.GetAsync<ResponseModel<InventoryDto>>($"Hotel/Inventory/GetDetail?Id={id}");
            return data.Data;
        } 

        public async Task<ResponseModel<string>> Update(List<InventoryBasicUpdateModel> model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>($"Hotel/Inventory/UpdateList", new { InventoryList = model });
            return data;
        }

        public async Task<ResponseModel<string>> UpdateDetail(InventoryDto model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>($"Hotel/Inventory/Update", model);
            return data;
        }

        public async Task<List<InventoryDtoForRate>> GetListForRate(Guid hotelId, Guid ratePlanId, Guid RoomTypeId)
        {
            var data = await _client.GetAsync<ResponseModel<List<InventoryDtoForRate>>>
                ($"Hotel/Inventory/GetListForRate?HotelId={hotelId}&RatePlanId={ratePlanId}&RoomTypeId={RoomTypeId}");
            return data.Data;
        }

        public async Task<ResponseModel<string>> DeleteConfiguration(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Hotel/Inventory/Configuration/Delete?Id={Id}");
            return data;
        }        
        
        public async Task<ResponseModel<string>> DeleteInclusion(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Hotel/Inventory/Inclusion/Delete?Id={Id}");
            return data;
        }

        public async Task<List<HotelRoomAttributeDto>> GetAttributeDetails(Guid id)
        {
            var data = await _client.GetAsync<ResponseModel<List<HotelRoomAttributeDto>>>($"Hotel/HotelRoomAttribute/GetList?BeddingRoomTypeMatrixId={id}");
            return data.Data;
        }

        public async Task<ResponseModel<string>> SaveHotelRoomAttribute(HotelRoomAttributeCreateModal model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Hotel/HotelRoomAttribute/Create", model);
            return data;
        }
    }
}
