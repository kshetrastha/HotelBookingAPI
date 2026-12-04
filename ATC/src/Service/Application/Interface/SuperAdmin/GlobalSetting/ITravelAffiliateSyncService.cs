using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.GlobalSetting.TravelAffiliateSync;

namespace Application.Interface.SuperAdmin.GlobalSetting
{
    public interface ITravelAffiliateSyncService : ITransientService
    {
        Task<ResponseModel<Guid>> Start(StartTravelAffiliateSyncModel model);
        Task<TravelAffiliateSyncPageModel<TravelAffiliateSyncRunModel>> GetRuns(TravelAffiliateSyncRunFilter filter);
        Task<ResponseModel<TravelAffiliateSyncRunDetailModel>> GetRun(Guid id);
        Task<TravelAffiliateSyncPageModel<TravelAffiliateSyncItemModel>> GetItems(TravelAffiliateSyncItemFilter filter);
    }
}
