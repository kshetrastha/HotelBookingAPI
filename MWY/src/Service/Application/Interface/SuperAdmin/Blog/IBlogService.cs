using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Blog;
using Application.Models.SuperAdmin.TourGuide.TourModel;

namespace Application.Interface.SuperAdmin.Blog
{
    public interface IBlogService : ITransientService
    {
        Task<ResponseModel<Guid>> CreateUpdate(BlogCreateUpdateModel model);
        Task<ResponseModel<string>> DeleteFile(Guid Id);
        Task<ResponseModel<string>> SaveContent(TourContentModel model);
        Task<BlogPaginationModel> GetAll(BlogPaginationModel model);
        Task<BlogCreateUpdateModel> GetDetail(Guid Id);
    }
}
