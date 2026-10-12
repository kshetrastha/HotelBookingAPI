using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.Property;
using Application.Models.SuperAdmin.Master.RoomAttribute;

namespace Application.Interface.SuperAdmin.Master
{
    public interface IRoomAttributeService: ITransientService
    {
        Task<RoomAttributePaginationModel> GetAllRoomAttribute(RoomAttributePaginationModel model);
        Task<ResponseModel<string>> Create(RoomAttributeCreateModel model);
        Task<ResponseModel<string>> Update(RoomAttributeUpdateModel model);
        Task<RoomAttributeDto> GetById(Guid Id);
        Task<ResponseModel<string>> Delete(Guid Id);
    }
}
