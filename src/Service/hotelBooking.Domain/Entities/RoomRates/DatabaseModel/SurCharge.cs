using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Domain.Entities.RoomRates.DatabaseModel
{
    [Table("SurCharge", Schema = "HotelRate")]

    public class SurCharge : EntityBase
    {
        public string Name { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string SelectedDays { get; set; }
        public double? Amount { get; set; }
        public bool IsAmountPercentage { get; set; }
        public bool IsChild { get; set; }

        [ForeignKey("RatePlanId")]
        public RatePlan RatePlan { get; set; }
        public Guid RatePlanId { get; set; }
        [ForeignKey("SurChargeTypeId")]
        public SurChargeType SurChargeType { get; set; }
        public Guid SurChargeTypeId { get; set; }
        [ForeignKey("HotelRoomTypeId")]
        public HotelRoomType HotelRoomType { get; set; }
        public Guid HotelRoomTypeId { get; set; }

    }
}
