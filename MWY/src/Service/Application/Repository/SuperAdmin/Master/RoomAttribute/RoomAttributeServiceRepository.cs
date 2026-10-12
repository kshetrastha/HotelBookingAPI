using Application.Interface;
using Application.Interface.SuperAdmin.Master;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.Property;
using Application.Models.SuperAdmin.Master.RoomAttribute;

namespace Application.Repository.SuperAdmin.Master.RoomAttribute
{
    public class RoomAttributeServiceRepository: IRoomAttributeService
    {
        private readonly IClientService _client;
        public RoomAttributeServiceRepository(IClientService client)
        {
            _client = client;
        }
        public async Task<RoomAttributePaginationModel> GetAllRoomAttribute(RoomAttributePaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<RoomAttributePaginationModel>>("Master/RoomAttribute/GetList", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }
        public async Task<ResponseModel<string>> Create(RoomAttributeCreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Master/RoomAttribute/Create", model);
            return data;
        }
        public async Task<RoomAttributeDto> GetById(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<RoomAttributeDto>>($"Master/RoomAttribute/GetDetail?Id={Id}");
            return data.Data;
        }
        public async Task<ResponseModel<string>> Update(RoomAttributeUpdateModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Master/RoomAttribute/Update", model);
            return data;
        }
        public async Task<ResponseModel<string>> Delete(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Master/RoomAttribute/Delete?Id={Id}");
            return data;
        }


    }
}
