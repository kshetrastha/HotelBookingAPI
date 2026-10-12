using Application.Models.Common;
using Application.Models.SuperAdmin.Master.Common;

namespace Application.Models.SuperAdmin.Master.RestrictionType
{
    public class RestrictionTypePaginationModel
    {
        public RestrictionTypePaginationModel() => PaginationSetting = new PaginationModel();

        public PaginationModel PaginationSetting { get; set; }
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
        public List<RestrictionTypeDto> RestrictionTypeList { get; set; }
    }
    public class RestrictionTypeDto : MasterDetailDto
    {

    }
}
