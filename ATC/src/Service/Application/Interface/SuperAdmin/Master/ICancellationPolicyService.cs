using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.Common;
using Application.Models.SuperAdmin.Master.CancellationMaster;

namespace Application.Interface.SuperAdmin.Master
{
    public interface ICancellationPolicyService : ITransientService
    {
        Task<CancellationPolicyPaginationModel> GetList(CancellationPolicyPaginationModel model);
        Task<ResponseModel<string>> Create(CancellationPolicyCreateModel model);
        Task<ResponseModel<string>> Update(CancellationPolicyUpdateModel model);
        Task<CancellationPolicyDto> GetById(Guid Id);
        Task<ResponseModel<string>> Delete(Guid Id);
        Task<ResponseModel<List<HotelDropdownModel>>> GetAll();
    }
}
