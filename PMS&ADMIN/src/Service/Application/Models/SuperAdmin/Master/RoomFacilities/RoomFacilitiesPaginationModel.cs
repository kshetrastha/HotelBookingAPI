using Application.Models.Common;
using Application.Models.SuperAdmin.Master.Common;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.Master.RoomFacilities
{
    public class RoomFacilitiesPaginationModel
    {
        public RoomFacilitiesPaginationModel() => PaginationSetting = new PaginationModel();

        public PaginationModel PaginationSetting { get; set; }
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
        [JsonIgnore]
        public List<RoomFacilitiesDto> RoomFacilitiesList { get; set; }
    }
    public class RoomFacilitiesDto : MasterDetailDto
    {

    }
}
