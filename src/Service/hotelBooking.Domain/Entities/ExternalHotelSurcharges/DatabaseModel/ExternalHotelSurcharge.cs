using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Shared.Enumerations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Domain.Entities.ExternalHotelSurcharges.DatabaseModel
{
    [Table("ExternalHotelSurcharge", Schema = "Setting")]
    public class ExternalHotelSurcharge : EntityBase
    {
        public string Name { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string SelectedDays { get; set; }
        public double? Amount { get; set; }
        public bool IsAmountPercentage { get; set; }
        [ForeignKey("SurChargeTypeId")]
        public SurChargeType SurChargeType { get; set; }
        public Guid SurChargeTypeId { get; set; }
        public int RoomCategory { get; set; } 
        public BookingEndPoint Source { get; set; }
        public Guid SurchargeId { get; set; }
    }
}
