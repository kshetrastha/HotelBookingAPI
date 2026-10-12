using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Setting;
using hotelBooking.Domain.Entities.Settings.DataTransferObject;
using hotelBooking.Domain.Entities.Tenant.DatabaseEntity;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Tenant.Commands.CreateTenant
{
    // Application/Tenants/Commands/CreateTenant/CreateTenantCommandHandler.cs
    public class CreateTenantCommandHandler : IRequestHandler<CreateTenantCommand, ResponseModel<TenantDto>>
    {
        private readonly ITenantRepository _tenantRepository;

        public CreateTenantCommandHandler(ITenantRepository tenantRepository)
        {
            _tenantRepository = tenantRepository;
        }

        public async Task<ResponseModel<TenantDto>> Handle(CreateTenantCommand request, CancellationToken cancellationToken)
        {
            var tenant = new Tenants
            {
                Id = Guid.NewGuid(),
                Key = request.Key,
                Name = request.Name,
                IsActive = request.IsActive
            };

            var created = await _tenantRepository.CreateAsync(tenant, cancellationToken);

            var dto = new TenantDto
            {
                Id = created.Id,
                Key = created.Key,
                Name = created.Name,
                IsActive = created.IsActive
            };

            return new ResponseModel<TenantDto>(true, "Tenant created successfully.", dto);
        }
    }
}
