using Application.Models.Common;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.Region.Country
{
    public class CountryPaginationModel
    {
        public CountryPaginationModel() => PaginationSetting = new PaginationModel();

        public PaginationModel PaginationSetting { get; set; }
        public string? Keyword { get; set; }
        public bool GetOnlyTravelAffiliate { get; set; }
        [JsonIgnore]
        public List<CountryDetailModel> DataList { get; set; }
    }
}
