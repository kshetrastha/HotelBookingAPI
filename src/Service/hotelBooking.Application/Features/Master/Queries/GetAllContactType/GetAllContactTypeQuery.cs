using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Master.Queries.GetAllContactType.Model;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Master.Queries.GetAllContactType
{
    public class GetAllContactTypeQuery : IRequest<ResponseModel<List<BasicContactTypeDto>>>
    {
    }
}
