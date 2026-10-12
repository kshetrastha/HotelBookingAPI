using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Settings.DataTransferObject;
using MediatR;

namespace hotelBooking.Application.Features.Tenant.Commands.UpdateTenant
{
    public class UpdateTenantCommand : IRequest<ResponseModel<TenantDto>>
    {
        public Guid Id { get; set; }
        public string Key { get; set; } = null!;
        public string Name { get; set; } = null!;
        public bool IsActive { get; set; }
    }
}
