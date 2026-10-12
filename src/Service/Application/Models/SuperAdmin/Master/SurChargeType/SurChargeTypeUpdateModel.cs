using Application.Enum;
using Application.Models.SuperAdmin.Master.Common;

namespace Application.Models.SuperAdmin.Master.SurChargeType
{
    public class SurChargeTypeUpdateModel :MasterUpdateModel
    {
        public AccommodationType AccommodationType { get; set; }
        public AccommodationPeriodType AccommodationPeriodType { get; set; }
    }
}
