using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.HotelRoom.Configuration;
using Application.Models.SuperAdmin.HotelRoom.HotelBedding;
using Application.Models.SuperAdmin.HotelRoom.RoomType;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Interface.SuperAdmin.HotelRoom
{
    public interface IHotelRoomService : ITransientService
    {
        Task<List<HotelRoomTypeDetailModel>> GetList(Guid Id);
        Task<List<HotelBeddingDetail>> GetAllBedding(Guid hotelId, Guid? roomTypeId);
        Task<ResponseModel<string>> Create(HotelRoomTypeCreateModel model);
        Task<HotelRoomTypeCreateModel> GetDetail(Guid roomTypeId);


        Task<ResponseModel<string>> Update(RoomTypeModel model);
        Task<BeddingConfigurationModel> GetConfiguration(Guid hotelId);
        Task<ResponseModel<string>> SaveConfiguration(BeddingConfigurationModel model);
        Task<List<SelectListItem>> GetAllRoomPhoto();
        Task<List<SelectListItem>> GetAllRoomTypeList(Guid hotelId);


        #region commentedSection
        //Task<ResponseModel<string>> Create(RoomTypeCreateModel model);
        //Task<RoomTypeUpdateModel> GetDetail(Guid roomId);
        //Task<ResponseModel<string>> Update(RoomTypeUpdateModel model);
        //Task<ResponseModel<string>> Delete(Guid roomId);
        //Task<RoomTypeDto> GetById(Guid Id);
        //Task<List<Select2DropdownModel>> GetDropdown(Guid hotelId);
        #endregion
    }
}
