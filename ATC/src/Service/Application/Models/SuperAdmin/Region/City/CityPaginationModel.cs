using Application.Models.Common;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.Region.City
{
    public class CityPaginationModel
    {
        public CityPaginationModel() => PaginationSetting = new PaginationModel();

        public PaginationModel PaginationSetting { get; set; }
        public string? Keyword { get; set; }
        public int CountryId { get; set; } = 1;
        public int StateId { get; set; } = 1;
        [JsonIgnore]
        public List<CityDetailModel> DataList { get; set; }
    }
}
