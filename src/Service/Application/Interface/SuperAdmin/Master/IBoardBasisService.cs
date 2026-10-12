using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.BoardBasis;

namespace Application.Interface.SuperAdmin.Master
{
    public interface IBoardBasisService : ITransientService
    {
        Task<BoardBasisPaginationModel> GetAll(BoardBasisPaginationModel model);
        Task<ResponseModel<string>> Create(BoardBasisCreateModel model);
        Task<ResponseModel<string>> Update(BoardBasisUpdateModel model);
        Task<BoardBasisDto> GetById(Guid Id);
        Task<ResponseModel<string>> Delete(Guid Id);
    }
}
