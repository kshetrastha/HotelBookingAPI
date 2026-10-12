using Application.Interface;
using Application.Interface.SuperAdmin.HotelRoom;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.Common;
using Application.Models.SuperAdmin.HotelRoom.Configuration;
using Application.Models.SuperAdmin.HotelRoom.HotelBedding;
using Application.Models.SuperAdmin.HotelRoom.RoomType;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Reflection;

namespace Application.Repository.SuperAdmin.HotelRoom.HotelRoomRepo
{
    public class HotelRoomRepository : IHotelRoomService
    {
        #region constructor
        private readonly IClientService _client;
        public HotelRoomRepository(IClientService client)
        {
            _client = client;
        }
        #endregion

        public async Task<List<HotelRoomTypeDetailModel>> GetList(Guid HotelId)
        {
            List<HotelRoomTypeDetailModel> model = new();
            var data = await _client.GetAsync<ResponseModel<List<HotelRoomTypeDetailModel>>>($"Hotel/HotelRoomType/GetList?HotelId={HotelId}");
            if (data.Succeeded)
            {
                model = data.Data;
            }
            return model;
        }

        public async Task<List<HotelBeddingDetail>> GetAllBedding(Guid hotelId, Guid? roomTypeId)
        {
            var data = await _client.GetAsync<ResponseModel<List<HotelBeddingDetail>>>($"Master/BeddingType/GetAll?HotelId={hotelId}" +
                $"&RoomTypeId={roomTypeId}");
            return data.Data;
        }

        public async Task<ResponseModel<string>> Create(HotelRoomTypeCreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>($"Hotel/HotelRoomType/Create", model);
            return data;
        }

        public async Task<HotelRoomTypeCreateModel> GetDetail(Guid roomTypeId)
        {
            var data = await _client.GetAsync<ResponseModel<HotelRoomTypeCreateModel>>($"Hotel/HotelRoomType/Detail?Id={roomTypeId}");
            return data.Data;
        }


        public async Task<ResponseModel<string>> Update(RoomTypeModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Hotel/HotelRoomType/Update", model);
            return data;
        }

        public async Task<BeddingConfigurationModel> GetConfiguration(Guid hotelId)
        {
            var data = await _client.GetAsync<ResponseModel<BeddingConfigurationModel>>($"Hotel/HotelRoomType/GetRoomBeddingList?HotelId={hotelId}");
            return data.Data;
        }



        public async Task<ResponseModel<string>> SaveConfiguration(BeddingConfigurationModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Hotel/HotelRoomType/UpdateRoomBeddingList", model);
            return data;
        }
        public async Task<List<SelectListItem>> GetAllRoomPhoto()
        {
            var data = await _client.GetAsync<ResponseModel<List<HotelDropdownModel>>>("Master/RoomPhoto/GetAll");
            var selectListItem = data.Data.Select(x => new SelectListItem() { Value = x.Id.ToString(), Text = x.Name.ToString() }).ToList();
            return selectListItem;
        }

        public async Task<List<SelectListItem>> GetAllRoomTypeList(Guid hotelId)
        {
            var data = await _client.GetAsync<ResponseModel<List<HotelDropdownModel>>>($"Hotel/HotelRoomType/GetAll?HotelId={hotelId}");
            var selectListItem = data.Data.Select(x => new SelectListItem() { Value = x.Id.ToString(), Text = x.Name.ToString() }).ToList();
            return selectListItem;
        }

        




        #region commentedSection
        //public async Task<ResponseModel<string>> Create(RoomTypeCreateModel model)
        //{
        //    var data = await _client.PostAsync<ResponseModel<string>>("Hotel/HotelRoomType/Create", model);
        //    return data;
        //}

        //public async Task<ResponseModel<string>> Update(RoomTypeUpdateModel model)
        //{
        //    var data = await _client.PostAsync<ResponseModel<string>>("Hotel/HotelRoomType/Update", model);
        //    return data;
        //}
        //public async Task<List<Select2DropdownModel>> GetDropdown(Guid hotelId)
        //{
        //    var data = await _client.GetAsync<ResponseModel<List<HotelDropdownModel>>>($"Master/RoomType/GetDropdown?HotelId={hotelId}");
        //    data.Data.Insert(0, new HotelDropdownModel { Id = new Guid(), Name = "Select Room Type" });
        //    return data.Data.Select(x => new Select2DropdownModel { Id = x.Id, Text = x.Name }).ToList();
        //}

        //public async Task<RoomTypeDto> GetById(Guid Id)
        //{
        //    var data = await _client.GetAsync<ResponseModel<RoomTypeDto>>($"Hotel/HotelRoomType/GetDetail?Id={Id}");
        //    return data.Data;
        //}
        #endregion
    }
}
