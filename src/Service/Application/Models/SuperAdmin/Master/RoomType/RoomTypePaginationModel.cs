using Application.Models.Common;
using Application.Models.SuperAdmin.Master.Common;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.Master.RoomType
{
    public class RoomTypePaginationModel
    {
        public RoomTypePaginationModel() => PaginationSetting = new PaginationModel();

        public PaginationModel PaginationSetting { get; set; }
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
        [JsonIgnore]
        public List<RoomTypeDto> RoomTypeList { get; set; }
    }
    public class RoomTypeDto : MasterDetailDto
    {
    }
}
