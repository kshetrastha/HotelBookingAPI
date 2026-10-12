using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.RoomFacilities;

namespace Application.Interface.SuperAdmin.Master
{
    public interface IRoomFacilitiesService : ITransientService
    {
        Task<RoomFacilitiesPaginationModel> GetAll(RoomFacilitiesPaginationModel model);
        Task<ResponseModel<string>> Create(RoomFacilitiesCreateModel model);
        Task<ResponseModel<string>> Update(RoomFacilitiesUpdateModel model);
        Task<RoomFacilitiesDto> GetDetail(Guid Id);
        Task<ResponseModel<string>> Delete(Guid Id);
    }
}
