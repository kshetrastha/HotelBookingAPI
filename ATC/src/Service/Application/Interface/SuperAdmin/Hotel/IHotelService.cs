using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.Common;
using Application.Models.SuperAdmin.Hotel.HotelModel;
using Application.Models.SuperAdmin.Hotel.HotelPayment;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Interface.SuperAdmin.Hotel
{
    public interface IHotelService : ITransientService
    {
        Task<HotelDetailPaginationModel> GetAll(HotelDetailPaginationModel model);
        Task<ResponseModel<string>> Create(HotelCreateModel model);
        Task<HotelUpdateModel> GetDetail(Guid hotelId);
        Task<HotelNameModel> GetName(Guid hotelId);
        Task<ResponseModel<string>> Update(HotelUpdateModel model);
        Task<ResponseModel<string>> Delete(Guid Id);
        Task<HotelConfigurationDetailModel> GetConfiguration(Guid hotelId);
        Task<ResponseModel<string>> Create(HotelConfigurationCreateModel model);
        Task<ResponseModel<string>> Update(HotelConfigurationUpdateModel model);
        Task<ResponseModel<string>> DeleteConfig(Guid Id);
        Task<ResponseModel<string>> DeleteChildConfig(Guid Id);
        Task<List<SelectListItem>> GetAllPhotoCategory();
        Task<List<SelectListItem>> GetAllRoomPhoto();
        Task<ResponseModel<List<Guid>>> ImageUpload(FileUploadModel model);
        Task<ResponseModel<List<FileListModel>>> GetImageByCategoryId(Guid hotelId, Guid FileTypeId);
        Task<ResponseModel<string>> DeleteImagesById(List<Guid> DeletedFile);
        Task<ResponseModel<string>> UpLoadHotelImage(SaveImageIdsModel model);
        Task<ResponseModel<string>> UpdateStatus(Guid Id, bool IsActive);

        #region Payment
        Task<HotelPaymentConfigModel> GetPayment(Guid hotelId);
        Task<ResponseModel<string>> UpdatePayment(HotelPaymentConfigModel model);
        #endregion
    }
}
