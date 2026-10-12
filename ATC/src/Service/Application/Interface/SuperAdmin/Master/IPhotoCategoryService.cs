using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.PhotoCategory;

namespace Application.Interface.SuperAdmin.Master
{
    public interface IPhotoCategoryService : ITransientService
    {
        Task<PhotoCategoryPaginationModel> GetAll(PhotoCategoryPaginationModel model);
        Task<ResponseModel<string>> Create(PhotoCategoryCreateModel model);
        Task<ResponseModel<string>> Update(PhotoCategoryUpdateModel model);
        Task<PhotoCategoryDto> GetDetail(Guid Id);
        Task<ResponseModel<string>> Delete(Guid Id);
    }
}
