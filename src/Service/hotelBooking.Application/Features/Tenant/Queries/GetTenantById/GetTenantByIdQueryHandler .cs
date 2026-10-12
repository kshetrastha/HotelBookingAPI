using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Setting;
using hotelBooking.Domain.Entities.Settings.DataTransferObject;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Tenant.Queries.GetTenantById
{
    // Application/Tenants/Queries/GetTenantById/GetTenantByIdQueryHandler.cs
    public class GetTenantByIdQueryHandler : IRequestHandler<GetTenantByIdQuery, ResponseModel<TenantDto>>
    {
        private readonly ITenantRepository _tenantRepository;

        public GetTenantByIdQueryHandler(ITenantRepository tenantRepository)
        {
            _tenantRepository = tenantRepository;
        }

        public async Task<ResponseModel<TenantDto>> Handle(GetTenantByIdQuery request, CancellationToken cancellationToken)
        {
            var tenant = await _tenantRepository.GetByIdAsync(request.Id, cancellationToken);
            if (tenant is null)
            {
                return new ResponseModel<TenantDto>(false, $"Tenant with Id '{request.Id}' was not found.", default!)
                {
                    Errors = new[] { "TenantNotFound" }
                };
            }

            var dto = new TenantDto
            {
                Id = tenant.Id,
                Key = tenant.Key,
                Name = tenant.Name,
                IsActive = tenant.IsActive
            };

            return new ResponseModel<TenantDto>(dto);
        }
    }
}
