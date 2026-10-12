using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Setting;
using hotelBooking.Domain.Entities.Settings.DataTransferObject;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Tenant.Commands.UpdateTenant
{
    // Application/Tenants/Commands/UpdateTenant/UpdateTenantCommandHandler.cs
    public class UpdateTenantCommandHandler : IRequestHandler<UpdateTenantCommand, ResponseModel<TenantDto>>
    {
        private readonly ITenantRepository _tenantRepository;

        public UpdateTenantCommandHandler(ITenantRepository tenantRepository)
        {
            _tenantRepository = tenantRepository;
        }

        public async Task<ResponseModel<TenantDto>> Handle(UpdateTenantCommand request, CancellationToken cancellationToken)
        {
            var existing = await _tenantRepository.GetByIdAsync(request.Id, cancellationToken);
            if (existing is null)
            {
                return new ResponseModel<TenantDto>(false, $"Tenant with Id '{request.Id}' was not found.", default!)
                {
                    Errors = new[] { "TenantNotFound" }
                };
            }

            existing.Key = request.Key;
            existing.Name = request.Name;
            existing.IsActive = request.IsActive;

            var updated = await _tenantRepository.UpdateAsync(existing, cancellationToken);

            var dto = new TenantDto
            {
                Id = updated.Id,
                Key = updated.Key,
                Name = updated.Name,
                IsActive = updated.IsActive
            };

            return new ResponseModel<TenantDto>(true, "Tenant updated successfully.", dto);
        }
    }
}
