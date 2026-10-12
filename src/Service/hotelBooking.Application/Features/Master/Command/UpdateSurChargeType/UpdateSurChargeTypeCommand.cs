using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using hotelBooking.Shared.Enumerations.HotelEnumerations;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Master.Command.UpdateSurChargeType
{
    public class UpdateSurChargeTypeCommand : MasterUpdateModel, IRequest<ResponseModel<string>> 
    {
        public AccommodationType AccommodationType { get; set; }
        public AccommodationPeriodType AccommodationPeriodType { get; set; }
    }
}
