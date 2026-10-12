using Application.Models.Common;
using Application.Models.SuperAdmin.Master.Common;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.Master.Amenities
{
    public class AmenitiesPaginationModel
    {
        public AmenitiesPaginationModel() => PaginationSetting = new PaginationModel();

        public PaginationModel PaginationSetting { get; set; }
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
        [JsonIgnore]
        public List<AmenitiesDto> AmenitiesList { get; set; }
    }
    public class AmenitiesDto : MasterDetailDto
    {
    }
}
