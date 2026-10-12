using Application.Models.Common;
using Application.Models.SuperAdmin.Master.Common;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.Master.ClientType
{
    public class ClientTypePaginationModel
    {
        public ClientTypePaginationModel() => PaginationSetting = new PaginationModel();

        public PaginationModel PaginationSetting { get; set; }
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
        [JsonIgnore]
        public List<ClientTypeDto> ClientTypeList { get; set; }
    }
    public class ClientTypeDto : MasterDetailDto
    {
    }
}
