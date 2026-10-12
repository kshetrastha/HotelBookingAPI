using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Settings.DataTransferObject;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Tenant.Queries.GetTenantById
{
    public class GetTenantByIdQuery : IRequest<ResponseModel<TenantDto>>
    {
        public Guid Id { get; }

        public GetTenantByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}
