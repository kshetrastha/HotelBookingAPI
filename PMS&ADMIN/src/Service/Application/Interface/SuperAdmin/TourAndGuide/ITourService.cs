using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.TourGuide.TourModel;

namespace Application.Interface.SuperAdmin.TourAndGuide
{
    public interface ITourService : ITransientService
    {
        Task<TourPaginationModel> GetAll(TourPaginationModel model);
        Task<TourCreateUpdateModel> GetDetail(Guid ID);
        Task<ResponseModel<string>> Create(TourCreateUpdateModel model);
        Task<ResponseModel<string>> Edit(TourCreateUpdateModel model);
        Task<ResponseModel<string>> SaveContent(TourContentModel model);
        Task<ResponseModel<string>> DeleteFile(Guid Id);
    }
}
