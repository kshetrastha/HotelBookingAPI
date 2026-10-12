using hotelBooking.Domain.Common.CommonDto;
using hotelBooking.Shared.Enumerations.HotelEnumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Domain.Entities.Master.DataTransferObjects
{
    public class SurChargeTypeDto : MasterDto
    {
        public AccommodationType AccommodationType { get; set; }
        public AccommodationPeriodType AccommodationPeriodType { get; set; }
    }
}
