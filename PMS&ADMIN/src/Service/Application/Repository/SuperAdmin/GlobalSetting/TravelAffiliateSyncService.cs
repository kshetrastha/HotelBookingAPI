using Application.Interface;
using Application.Interface.SuperAdmin.GlobalSetting;
using Application.Models.Common;
using Application.Models.SuperAdmin.GlobalSetting.TravelAffiliateSync;

namespace Application.Repository.SuperAdmin.GlobalSetting
{
    public class TravelAffiliateSyncService : ITravelAffiliateSyncService
    {
        private readonly IClientService _clientService;

        public TravelAffiliateSyncService(IClientService clientService)
        {
            _clientService = clientService;
        }

        public async Task<ResponseModel<Guid>> Start(StartTravelAffiliateSyncModel model)
        {
            var body = new { CountryIds = model.CountryIds ?? new List<int>(), Steps = model.Steps ?? new List<string>() };
            var endpoint = model.Scope == "Country" ? "TravelAffiliateSync/Country" : "TravelAffiliateSync/All";
            return await _clientService.PostAsync<ResponseModel<Guid>>(endpoint, body);
        }

        public async Task<TravelAffiliateSyncPageModel<TravelAffiliateSyncRunModel>> GetRuns(TravelAffiliateSyncRunFilter filter)
        {
            var url = $"TravelAffiliateSync/Runs?PageNumber={filter.PageNumber}&PageSize={filter.PageSize}"
                      + $"&Status={Uri.EscapeDataString(filter.Status ?? "")}&TriggerSource={Uri.EscapeDataString(filter.TriggerSource ?? "")}";
            var data = await _clientService.GetAsync<ResponseModel<TravelAffiliateSyncPageModel<TravelAffiliateSyncRunModel>>>(url);
            return data?.Data ?? new();
        }

        public async Task<ResponseModel<TravelAffiliateSyncRunDetailModel>> GetRun(Guid id)
        {
            return await _clientService.GetAsync<ResponseModel<TravelAffiliateSyncRunDetailModel>>($"TravelAffiliateSync/Runs/{id}");
        }

        public async Task<TravelAffiliateSyncPageModel<TravelAffiliateSyncItemModel>> GetItems(TravelAffiliateSyncItemFilter filter)
        {
            var url = $"TravelAffiliateSync/Runs/{filter.RunId}/Items?PageNumber={filter.PageNumber}&PageSize={filter.PageSize}"
                      + $"&Step={Uri.EscapeDataString(filter.Step ?? "")}&Action={Uri.EscapeDataString(filter.Action ?? "")}"
                      + $"&Search={Uri.EscapeDataString(filter.Search ?? "")}";
            var data = await _clientService.GetAsync<ResponseModel<TravelAffiliateSyncPageModel<TravelAffiliateSyncItemModel>>>(url);
            return data?.Data ?? new();
        }
    }
}
