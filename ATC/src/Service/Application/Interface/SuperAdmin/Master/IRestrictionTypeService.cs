using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.RestrictionType;

namespace Application.Interface.SuperAdmin.Master
{
    public interface IRestrictionTypeService : ITransientService
    {
        Task<RestrictionTypePaginationModel> GetAllRestrictionType(RestrictionTypePaginationModel model);
        Task<ResponseModel<string>> Create(RestrictionTypeCreateModel model);
        Task<ResponseModel<RestrictionTypeDto>> GetDetail(Guid Id);
        Task<ResponseModel<string>> Update(RestrictionTypeUpdateModel model);
        Task<ResponseModel<string>> Delete(Guid Id);
    }
}
