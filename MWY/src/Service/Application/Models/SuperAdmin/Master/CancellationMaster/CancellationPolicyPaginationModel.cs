using Application.Models.Common;
using Application.Models.SuperAdmin.Master.Common;

namespace Application.Models.SuperAdmin.Master.CancellationMaster
{
    public class CancellationPolicyPaginationModel
    {
        public CancellationPolicyPaginationModel() => PaginationSetting = new PaginationModel();

        public PaginationModel PaginationSetting { get; set; }
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
        public List<CancellationPolicyDto> PolicyList { get; set; }
    }
    public class CancellationPolicyDto : MasterDetailDto
    {
    }
}
