using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.GlobalSetting.GlobalConfig;

namespace Application.Interface.SuperAdmin.GlobalSetting
{
    public interface IGlobalSettingService : ITransientService
    {
        Task<ResponseModel<string>> Create(GlobalSettingDto model);
        Task<List<GlobalSettingDto>> GetAll();
    }
}
