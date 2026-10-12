using Application.Models.Common;
using Application.Models.SuperAdmin.Master.Common;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.Master.Facilities
{
    public class FacilitiesPaginationModel
    {
        public FacilitiesPaginationModel() => PaginationSetting = new PaginationModel();

        public PaginationModel PaginationSetting { get; set; }
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
        [JsonIgnore]
        public List<FacilitiesDto> FacilitiesList { get; set; }
    }
    public class FacilitiesDto : MasterDetailDto
    {
    }
}
