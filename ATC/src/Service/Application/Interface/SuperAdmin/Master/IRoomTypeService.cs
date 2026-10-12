using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.RoomType;

namespace Application.Interface.SuperAdmin.Master
{
    public interface IRoomTypeService : ITransientService
    {
        Task<RoomTypePaginationModel> GetAllRoomType(RoomTypePaginationModel model);
        Task<ResponseModel<string>> Create(RoomTypeCreateModel model);
        Task<ResponseModel<string>> Update(RoomTypeUpdateModel model);
        Task<RoomTypeDto> GetById(Guid Id);
        Task<ResponseModel<string>> Delete(Guid Id);
    }
}
