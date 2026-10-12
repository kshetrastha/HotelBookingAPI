using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Settings.DataTransferObject;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Tenant.Commands.CreateTenant
{
    public class CreateTenantCommand : IRequest<ResponseModel<TenantDto>>
    {
        public string Key { get; set; } = null!;
        public string Name { get; set; } = null!;
        public bool IsActive { get; set; } = true;
    }
}
