using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.DynamiPage;

namespace Application.Interface.SuperAdmin.DynamicPage
{
    public interface IDynamicPageService : ITransientService
    {
        Task<List<DynamicPageDto>> GetAll();
        Task<ResponseModel<string>> Update(DynamicPageDto model);
        Task<ResponseModel<DynamicPageDto>> Detail(Application.Enum.DynamicPage settingType);
    }
}
