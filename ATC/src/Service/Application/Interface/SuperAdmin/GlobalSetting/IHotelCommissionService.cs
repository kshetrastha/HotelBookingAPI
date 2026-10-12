using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.GlobalSetting.HotelCommission;

namespace Application.Interface.SuperAdmin.GlobalSetting
{
    public interface IHotelCommissionService : ITransientService
    {
        Task<ResponseModel<string>> Create(HotelCommissionModel model);
        Task<List<HotelCommissionModel>> GetAll(string? Keyword);
    }
}
