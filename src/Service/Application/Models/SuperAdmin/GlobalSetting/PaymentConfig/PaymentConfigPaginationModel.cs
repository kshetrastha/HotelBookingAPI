using Application.Models.Common;

namespace Application.Models.SuperAdmin.GlobalSetting.PaymentConfig
{
    public class PaymentConfigPaginationModel
    {
        public PaymentConfigPaginationModel() => PaginationSetting = new PaginationModel();
        public PaginationModel PaginationSetting { get; set; }
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
        public List<SenangPayConfigDto> DataList { get; set; }
    }
}
