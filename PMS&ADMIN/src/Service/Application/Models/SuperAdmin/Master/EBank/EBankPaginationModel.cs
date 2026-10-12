using Application.Models.Common;

namespace Application.Models.SuperAdmin.Master.EBank
{
    public class EBankPaginationModel
    {
        public EBankPaginationModel() => PaginationSetting = new PaginationModel();
        public PaginationModel PaginationSetting { get; set; }
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
        public List<EBankDto> DataList { get; set; }
    }
}
