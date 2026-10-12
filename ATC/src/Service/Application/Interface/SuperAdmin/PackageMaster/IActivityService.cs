using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.PackageMaster.Activity;

namespace Application.Interface.SuperAdmin.PackageMaster;

public interface IActivityService : ITransientService
{
    Task<ActivityPaginationModel> GetAll(ActivityPaginationModel model);
    Task<ResponseModel<string>> Create(ActivityCreateModel model);
    Task<ResponseModel<string>> Update(ActivityUpdateModel model);
    Task<ActivityDto> GetDetail(Guid Id);
    Task<ResponseModel<string>> Delete(Guid Id);
}
