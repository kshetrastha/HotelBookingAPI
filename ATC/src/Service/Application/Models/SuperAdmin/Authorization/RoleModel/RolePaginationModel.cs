using Application.Models.Common;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.Authorization.RoleModel
{
    public class RolePaginationModel
    {
        public RolePaginationModel() => PaginationSetting = new PaginationModel();

        public PaginationModel PaginationSetting { get; set; }
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
        [JsonIgnore]
        public List<RoleListDto> DataList { get; set; }
    }
}
