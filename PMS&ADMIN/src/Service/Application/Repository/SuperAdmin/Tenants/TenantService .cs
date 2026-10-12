using Application.Interface;
using Application.Interface.SuperAdmin.Tenants;
using Application.Models.Common;
using Application.Models.SuperAdmin.GlobalSetting.HotelSupplierSetting;
using Application.Models.SuperAdmin.Tenant;

namespace Application.Repository.SuperAdmin.Tenants
{
    // Infrastructure/Repository/SuperAdmin/TenantService.cs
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

        public async Task<TenantDto> GetById(Guid id)
        {
            var response = await _clientService.GetAsync<ResponseModel<TenantDto>>($"{BaseUrl}/{id}");
            return response?.Data ?? new TenantDto();
        }

        public async Task<ResponseModel<TenantDto>> CreateUpdate(TenantDto model)
        {
            // Id empty/default => Create (POST), otherwise Update (PUT)
            if (model.Id == Guid.Empty)
            {
                return await _clientService.PostAsync<ResponseModel<TenantDto>>(BaseUrl, model);
            }

            return await _clientService.PutAsync<ResponseModel<TenantDto>>($"{BaseUrl}/{model.Id}", model);
        }

        public async Task<ResponseModel<string>> ChangeStatus(ToggleStatusModel model)
        {
            // Fetch current tenant, flip IsActive, reuse the Update endpoint
            var tenant = await GetById(model.Id);
            if (tenant == null || tenant.Id == Guid.Empty)
            {
                return new ResponseModel<string>
                {
                    Succeeded = false,
                    Message = "Tenant not found.",
                    Errors = new[] { "TenantNotFound" }
                };
            }

            tenant.IsActive = model.IsActive;

            var updateResult = await _clientService.PutAsync<ResponseModel<TenantDto>>($"{BaseUrl}/{tenant.Id}", tenant);

            return new ResponseModel<string>
            {
                Succeeded = updateResult.Succeeded,
                Message = updateResult.Succeeded ? "Status updated successfully." : updateResult.Message,
                Errors = updateResult.Errors
            };
        }
    }
}
