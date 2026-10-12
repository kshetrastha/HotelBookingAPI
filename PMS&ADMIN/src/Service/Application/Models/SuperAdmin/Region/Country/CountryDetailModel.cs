using Application.Models.Common;

namespace Application.Models.SuperAdmin.Region.Country
{
    public class CountryDetailModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Alpha2Code { get; set; }
        public string Alpha3Code { get; set; }
        public string DialCode { get; set; }
        public string Currency { get; set; }
    }
    public class CountryTpChangeModel
    {
        public List<int> CountryIds { get; set; } = new();
        public bool IsEnable { get; set; }
        public bool IsAllCountry { get; set; }
    }
    public class CountryTpChangeViewModel : CountryTpChangeModel
    {
        public List<RegionDropdownModel> Country { get; set; }

    }
}
