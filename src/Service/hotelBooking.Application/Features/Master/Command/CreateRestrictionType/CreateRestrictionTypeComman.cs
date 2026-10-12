using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Master.Command.CreateRestrictionType
{
    public class CreateRestrictionTypeComman: MasterCreateModel, IRequest<ResponseModel<string>>
    {
    }
}
