using Application.Interface;
using Application.Interface.SuperAdmin.Master;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.Common;
using Application.Models.SuperAdmin.Master.RoomPhoto;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Repository.SuperAdmin.Master.RoomPhoto
{
    public class RoomPhotoRepository : IRoomPhotoService
    {
        private readonly IClientService _client;
        public RoomPhotoRepository(IClientService client)
        {
            _client = client;
        }

        public async Task<RoomPhotoPaginationModel> GetAllRoomPhoto(RoomPhotoPaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<RoomPhotoPaginationModel>>("Master/RoomPhoto/GetList", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }
        public async Task<ResponseModel<string>> Create(RoomPhotoCreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Master/RoomPhoto/Create", model);
            return data;
        }
        public async Task<RoomPhotoDto> GetById(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<RoomPhotoDto>>($"Master/RoomPhoto/GetDetail?Id={Id}");
            return data.Data;
        }
        public async Task<ResponseModel<string>> Update(RoomPhotoUpdateModel model)
        {

            var data = await _client.PutAsync<ResponseModel<string>>("Master/RoomPhoto/Update", model);
            return data;

        }
        public async Task<ResponseModel<string>> Delete(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Master/RoomPhoto/Delete?Id={Id}");
            return data;
        }
        public async Task<List<SelectListItem>> GetAllRoomPhoto()
        {
            var data = await _client.GetAsync<ResponseModel<List<HotelDropdownModel>>>("Master/RoomPhoto/GetAll");
            var selectListItem = data.Data.Select(x => new SelectListItem() { Value = x.Id.ToString(), Text = x.Name.ToString() }).ToList();
            return selectListItem;
        }


    }
}
