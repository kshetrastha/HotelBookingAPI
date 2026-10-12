using Application.Enum;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.Common;

namespace Application.Models.SuperAdmin.Master.SurChargeType
{
    public class SurChargeTypePaginationModel
    {
        public SurChargeTypePaginationModel() => PaginationSetting = new PaginationModel();

        public PaginationModel PaginationSetting { get; set; }
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
        public List<SurChargeTypeDto> SurChagreTypeList { get; set; }
    }
    public class SurChargeTypeDto:MasterDetailDto
    {
        public AccommodationType AccommodationType { get; set; }
        public AccommodationPeriodType AccommodationPeriodType { get; set; }
    }
}
