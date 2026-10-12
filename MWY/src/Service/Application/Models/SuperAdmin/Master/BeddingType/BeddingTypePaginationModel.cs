using Application.Models.Common;
using Application.Models.SuperAdmin.Master.Common;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.Master.BeddingType
{
    public class BeddingTypePaginationModel
    {
        public BeddingTypePaginationModel() => PaginationSetting = new PaginationModel();

        public PaginationModel PaginationSetting { get; set; }
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
        [JsonIgnore]
        public List<BeddingTypeDto> TypeList { get; set; }
    }
    public class BeddingTypeDto : MasterDetailDto
    {
    }
}
