using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.EBank;

namespace Application.Interface.SuperAdmin.Master
{
    public interface IEBankService : ITransientService
    {
        Task<EBankPaginationModel> GetAll(EBankPaginationModel model);
        Task<ResponseModel<string>> Create(EBankCreateModel model);
        Task<ResponseModel<string>> Update(EBankUpdateModel model);
        Task<ResponseModel<string>> Delete(Guid Id);
        Task<EBankDto> GetDetail(Guid Id);
    }
}
