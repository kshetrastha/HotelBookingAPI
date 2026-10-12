using Application.Models.Common;
using Application.Models.SuperAdmin.Region.City;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.Region.State
{
    public class StatePaginationModel
    {
        public StatePaginationModel() => PaginationSetting = new PaginationModel();

        public PaginationModel PaginationSetting { get; set; }
        public string? Keyword { get; set; }
        public int CountryId { get; set; } = 1;
        [JsonIgnore]
        public List<StateDetailModel> DataList { get; set; }
    }
}
