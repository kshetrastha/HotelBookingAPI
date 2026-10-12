using Application.Models.Common;
using Application.Models.SuperAdmin.Master.Common;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.Master.RoomAmenities
{
    public class RoomAmenitiesPaginationModel
    {
        public RoomAmenitiesPaginationModel() => PaginationSetting = new PaginationModel();

        public PaginationModel PaginationSetting { get; set; }
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
        [JsonIgnore]
        public List<RoomAmenitiesDto> RoomAmenitiesList { get; set; }
    }
    public class RoomAmenitiesDto : MasterDetailDto
    {
    }
}
