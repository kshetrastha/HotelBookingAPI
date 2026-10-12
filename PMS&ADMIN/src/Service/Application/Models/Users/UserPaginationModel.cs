using Application.Models.Common;
using Application.Models.SuperAdmin.Authorization.RoleModel;
using System.Text.Json.Serialization;

namespace Application.Models.Users
{
    public class UserPaginationModel
    {
        public UserPaginationModel() => PaginationSetting = new PaginationModel();
        public PaginationModel PaginationSetting { get; set; }
        public string? Keyword { get; set; }

        [JsonIgnore]
        public List<UserListDto> DataList { get; set; }
    }
}
