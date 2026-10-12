using hotelBooking.Application.Common.Model;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.ExternalHotelSurcharges.Command.CreateSurcharge
{
    public class CreateExtSurchargeCommand : IRequest<ResponseModel<string>>
    {
        public string Name { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string SelectedDays { get; set; }
        public Guid SurChargeTypeId { get; set; }
        public double? Amount { get; set; }
        public bool IsAmountPercentage { get; set; }
        public Guid RatePlanId { get; set; }
        public bool IsChild { get; set; }
        public List<int> HotelRoomTypeIds { get; set; }
    }

    

}
