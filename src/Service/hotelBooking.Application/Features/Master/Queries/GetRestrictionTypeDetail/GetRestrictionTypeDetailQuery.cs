using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Master.Queries.GetRestrictionTypeDetail
{
    public class GetRestrictionTypeDetailQuery : IRequest<ResponseModel<RestrictionTypeDto>>
    {
        public Guid Id { get; set; }
    }
}
