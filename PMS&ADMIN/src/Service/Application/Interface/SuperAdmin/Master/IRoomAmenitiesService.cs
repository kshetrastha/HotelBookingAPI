using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.RoomAmenities;

namespace Application.Interface.SuperAdmin.Master
{
    public interface IRoomAmenitiesService : ITransientService
    {
        Task<RoomAmenitiesPaginationModel> GetAll(RoomAmenitiesPaginationModel model);
        Task<ResponseModel<string>> Create(RoomAmenitiesCreateModel model);
        Task<ResponseModel<string>> Update(RoomAmenitiesUpdateModel model);
        Task<RoomAmenitiesDto> GetById(Guid Id);
        Task<ResponseModel<string>> Delete(Guid Id);
    }
}
