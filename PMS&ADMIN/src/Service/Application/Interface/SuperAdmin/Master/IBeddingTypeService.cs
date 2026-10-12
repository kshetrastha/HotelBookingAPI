using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.BeddingType;

namespace Application.Interface.SuperAdmin.Master
{
    public interface IBeddingTypeService : ITransientService
    {
        Task<BeddingTypePaginationModel> GetAll(BeddingTypePaginationModel model);
        Task<ResponseModel<string>> Create(BeddingTypeCreateModel model);
        Task<ResponseModel<string>> Update(BeddingTypeUpdateModel model);
        Task<BeddingTypeDto> GetById(Guid Id);
        Task<ResponseModel<string>> Delete(Guid Id);
    }
}
