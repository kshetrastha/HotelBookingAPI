using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Setting;
using hotelBooking.Domain.Entities.Settings.DataTransferObject;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Tenant.Queries.GetTenantList
{
    // Application/Tenants/Queries/GetTenantList/GetTenantListQueryHandler.cs
    public class GetTenantListQueryHandler : IRequestHandler<GetTenantListQuery, ResponseModel<List<TenantDto>>>
    {
        private readonly ITenantRepository _tenantRepository;

        public GetTenantListQueryHandler(ITenantRepository tenantRepository)
        {
            _tenantRepository = tenantRepository;
        }

        public async Task<ResponseModel<List<TenantDto>>> Handle(GetTenantListQuery request, CancellationToken cancellationToken)
        {
            var tenants = await _tenantRepository.GetListAsync(cancellationToken);

            var dtoList = tenants.Select(t => new TenantDto
            {
                Id = t.Id,
                Key = t.Key,
                Name = t.Name,
                IsActive = t.IsActive
            }).ToList();

            return new ResponseModel<List<TenantDto>>(dtoList);
        }
    }
}
