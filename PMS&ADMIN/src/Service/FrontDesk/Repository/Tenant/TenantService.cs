using FrontDesk.Interface.Common;
using FrontDesk.Interface.Tebabt;
using FrontDesk.Models.Common;
using FrontDesk.Models.Tenant;

namespace FrontDesk.Repository.Tenant
{
    public class TenantService : ITenantService
    {
        private readonly IClientService _clientService;

        // Centralize the API base route so it's not repeated across every call
        private const string BaseUrl = "Tenants";

        public TenantService(IClientService clientService)
        {
            _clientService = clientService;
        }

        public async Task<List<TenantDto>> GetAllAsync()
        {
            var response = await _clientService.GetAsync<ResponseModel<List<TenantDto>>>(BaseUrl);
            return response?.Data ?? new List<TenantDto>();
        }
    }
}
