using Application.Interface;
using Application.Interface.SuperAdmin.Master;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.RoomType;

namespace Application.Repository.SuperAdmin.Master.RoomType
{
    public class RoomTypeRepository : IRoomTypeService
    {
        private readonly IClientService _client;
        public RoomTypeRepository(IClientService client)
        {
            _client = client;
        }

        public async Task<ResponseModel<string>> Create(RoomTypeCreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Master/RoomType/Create", model);
            return data;
        }

        public async Task<ResponseModel<string>> Delete(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Master/RoomType/Delete?Id={Id}");
            return data;
        }

        public async Task<RoomTypePaginationModel> GetAllRoomType(RoomTypePaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<RoomTypePaginationModel>>("Master/RoomType/GetList", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }

        public async Task<RoomTypeDto> GetById(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<RoomTypeDto>>($"Master/RoomType/GetDetail?Id={Id}");
            return data.Data;
        }

        public async Task<ResponseModel<string>> Update(RoomTypeUpdateModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Master/RoomType/Update", model);
            return data;
        }
    }
}
