using Application.Enum;
using Application.Models.SuperAdmin.Master.Common;

namespace Application.Models.SuperAdmin.Master.SurChargeType
{
    public class SurChargeTypeCreateModel : MasterCreateModel
    {
        public AccommodationType AccommodationType { get; set; }
        public AccommodationPeriodType AccommodationPeriodType { get; set; }

    }
}
