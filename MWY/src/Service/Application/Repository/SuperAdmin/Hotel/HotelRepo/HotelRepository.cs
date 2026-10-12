using Application.Helpers;
using Application.Interface;
using Application.Interface.SuperAdmin.Hotel;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.Common;
using Application.Models.SuperAdmin.Hotel.HotelModel;
using Application.Models.SuperAdmin.Hotel.HotelPayment;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Repository.SuperAdmin.Hotel.HotelRepo
{
    public class HotelRepository : IHotelService
    {
        private readonly IClientService _client;

        public HotelRepository(IClientService client)
        {
            _client = client;
        }

        public async Task<HotelDetailPaginationModel> GetAll(HotelDetailPaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<HotelDetailPaginationModel>>("Hotel/GetAll", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }
        public async Task<ResponseModel<string>> Create(HotelCreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Hotel/Create", model);
            return data;
        }
        public async Task<HotelUpdateModel> GetDetail(Guid hotelId)
        {
            var data = await _client.GetAsync<ResponseModel<HotelUpdateModel>>($"Hotel/GetDetails?Id={hotelId}");
            return data.Data;
        }
        public async Task<HotelNameModel> GetName(Guid hotelId)
        {
            var data = await _client.GetAsync<ResponseModel<HotelNameModel>>($"Hotel/GetHotelName?HotelId={hotelId}");
            return data.Data;
        }
        public async Task<ResponseModel<string>> Update(HotelUpdateModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Hotel/Update", model);
            return data;
        }
        public async Task<ResponseModel<string>> Delete(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Hotel/Delete?Id={Id}");
            return data;
        }
        public async Task<HotelConfigurationDetailModel> GetConfiguration(Guid hotelId)
        {
            var data = await _client.GetAsync<ResponseModel<HotelConfigurationDetailModel>>($"Hotel/GetHotelConfiguration?HotelId={hotelId}");
            if (data.Data == null)
            {
                HotelConfigurationDetailModel model = new HotelConfigurationDetailModel();
                model.HotelDetailsId = hotelId;
                model.TotalStories = null;
                return model;
            }
            else
            {
                data.Data.HotelDetailsId = hotelId;
                data.Data.TotalStories = data.Data.TotalStories == 0 ? null : data.Data.TotalStories;
            }
            return data.Data;
        }
        public async Task<ResponseModel<string>> Create(HotelConfigurationCreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>($"Hotel/CreateHotelConfiguration", model);
            return data;
        }
        public async Task<ResponseModel<string>> Update(HotelConfigurationUpdateModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>($"Hotel/UpdateHotelConfiguration", model);
            return data;
        }
        public async Task<ResponseModel<string>> DeleteConfig(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Hotel/DeleteHotelConfiguration?Id={Id}");
            return data;
        }
        public async Task<ResponseModel<string>> DeleteChildConfig(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Hotel/DeleteChildConfiguration?Id={Id}");
            return data;
        }
        public async Task<List<SelectListItem>> GetAllPhotoCategory()
        {
            //PaginationModel model = new();
            var data = await _client.GetAsync<ResponseModel<List<HotelDropdownModel>>>("Master/PhotoCategory/GetAll");
            var selectListItem = data.Data.Select(x => new SelectListItem() { Value = x.Id.ToString(), Text = x.Name.ToString() }).ToList();
            //selectListItem.Insert(0, new SelectListItem() { Value = new Guid().ToString(), Text = "Select Hotel Type" });
            return selectListItem;
        }
        public async Task<List<SelectListItem>> GetAllRoomPhoto()
        {
            var data = await _client.GetAsync<ResponseModel<List<HotelDropdownModel>>>("Master/RoomPhoto/GetAll");
            var selectListItem = data.Data.Select(x => new SelectListItem() { Value = x.Id.ToString(), Text = x.Name.ToString() }).ToList();
            return selectListItem;
        }
        public async Task<ResponseModel<List<Guid>>> ImageUpload(FileUploadModel model)
        {
            try
            {
                var response = await _client.PostAsync<ResponseModel<List<Guid>>>("Media/UploadFiles", model);
                return response;

            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<ResponseModel<List<FileListModel>>> GetImageByCategoryId(Guid hotelId, Guid FileTypeId)
        {
            try
            {
                var model = new GetFileListModel()
                {
                    HotelDetailId = hotelId,
                    PhotoCategoryId = FileTypeId
                };

                var response = await _client.PostAsync<ResponseModel<List<FileListModel>>>($"Hotel/GetFileList", model);
                return response;

            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<ResponseModel<string>> DeleteImagesById(List<Guid> DeletedFile)
        {
            try
            {

                var response = await _client.DeleteAsync<ResponseModel<string>>($"Hotel/DeleteFile?{DeletedFile.CommaSeperatedIds()}");
                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<ResponseModel<string>> UpLoadHotelImage(SaveImageIdsModel model)
        {
            try
            {
                var response = await _client.PostAsync<ResponseModel<string>>("Hotel/SaveFiles", model);
                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<ResponseModel<string>> UpdateStatus(Guid Id, bool IsActive)
        {
            var response = await _client.PutAsync<ResponseModel<string>>("Hotel/UpdateStatus", new
            {
                Id = Id,
                IsActive = IsActive
            });
            return response;
        }

        #region Payment
        public async Task<HotelPaymentConfigModel> GetPayment(Guid hotelId)
        {
            var data = await _client.GetAsync<ResponseModel<HotelPaymentConfigModel>>($"Hotel/HotelPaymentDetail?HotelDetailsId={hotelId}");
            if (data.Data == null)
            {
                HotelPaymentConfigModel model = new HotelPaymentConfigModel();
                model.HotelDetailsId = hotelId;
                return model;
            }
            return data.Data;
        }

        public async Task<ResponseModel<string>> UpdatePayment(HotelPaymentConfigModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Hotel/UpdatePaymentDetail", model);
            return data;
        }
        #endregion
    }
}
