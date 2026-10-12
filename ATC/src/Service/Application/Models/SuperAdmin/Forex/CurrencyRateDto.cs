using Application.Models.Common;
using Application.Models.SuperAdmin.Blog;

namespace Application.Models.SuperAdmin.Forex
{
    public class CurrencyRateDto
    {
        public string Currency { get; set; } = null!;
        public decimal Rate { get; set; }
        public int? CountryId { get; set; }
    }
    public class CreateCurrencyRateDto : CurrencyRateDto
    {
        public List<RegionDropdownModel> Country { get; set;  }
    }
    public class UpdateCurrencyRateDto : CreateCurrencyRateDto
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; }
    }
    public class CurrencyRateListModel : CurrencyRateDto
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; }
        public string? CountryName { get; set; }
    }
    public class CurrencyRatePaginationModel
    {
        public PaginationModel PaginationSetting { get; set; } = new();
        public string? Keyword { get; set; }

        public List<CurrencyRateListModel> DataList { get; set; }
    }

}
