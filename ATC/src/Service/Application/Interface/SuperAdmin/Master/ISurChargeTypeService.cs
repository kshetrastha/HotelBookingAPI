using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.SurChargeType;

namespace Application.Interface.SuperAdmin.Master
{
    public interface ISurChargeTypeService : ITransientService
    {
        Task<SurChargeTypePaginationModel> GetAll(SurChargeTypePaginationModel model);
        Task<ResponseModel<string>> Create(SurChargeTypeCreateModel model);
        Task<ResponseModel<string>> Update(SurChargeTypeUpdateModel model);
        Task<SurChargeTypeDto> GetDetail(Guid Id);
        Task<ResponseModel<string>> Delete(Guid Id);
    }
}
