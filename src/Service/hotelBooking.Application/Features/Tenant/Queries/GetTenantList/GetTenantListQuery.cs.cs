using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Settings.DataTransferObject;
using MediatR;

namespace hotelBooking.Application.Features.Tenant.Queries.GetTenantList
{
    public class GetTenantListQuery : IRequest<ResponseModel<List<TenantDto>>>
    {

    }
}