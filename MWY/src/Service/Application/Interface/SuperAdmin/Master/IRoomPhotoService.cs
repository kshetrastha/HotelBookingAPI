using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.Property;
using Application.Models.SuperAdmin.Master.RoomPhoto;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Interface.SuperAdmin.Master
{
    public interface IRoomPhotoService: ITransientService
    {
        Task<RoomPhotoPaginationModel> GetAllRoomPhoto(RoomPhotoPaginationModel model);
        Task<ResponseModel<string>> Create(RoomPhotoCreateModel model);
        Task<ResponseModel<string>> Update(RoomPhotoUpdateModel model);
        Task<List<SelectListItem>> GetAllRoomPhoto();
        Task<RoomPhotoDto> GetById(Guid Id);
        Task<ResponseModel<string>> Delete(Guid Id);
    }
}
