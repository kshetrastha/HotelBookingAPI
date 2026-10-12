using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Master.DatabaseModel
{
    [Table("SurChargeType", Schema = "Master")]
    public class SurChargeType : MasterEntityBase
    {
        public int AccommodationType { get; set; }
        public int AccommodationPeriodType { get; set; }
    }
}
