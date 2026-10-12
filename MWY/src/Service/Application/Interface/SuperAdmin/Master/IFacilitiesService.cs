using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.Facilities;

namespace Application.Interface.SuperAdmin.Master
{
    public interface IFacilitiesService : ITransientService
    {
        Task<FacilitiesPaginationModel> GetAll(FacilitiesPaginationModel model);
        Task<ResponseModel<string>> Create(FacilitiesCreateModel model);
        Task<ResponseModel<string>> Update(FacilitiesUpdateModel model);
        Task<FacilitiesDto> GetDetail(Guid Id);
        Task<ResponseModel<string>> Delete(Guid Id);
    }
}
