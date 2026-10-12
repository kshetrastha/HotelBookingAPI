using Application.Models.Common;
using Application.Models.SuperAdmin.Master.Common;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.Master.BoardBasis
{
    public class BoardBasisPaginationModel
    {
        public BoardBasisPaginationModel() => PaginationSetting = new PaginationModel();

        public PaginationModel PaginationSetting { get; set; }
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
        [JsonIgnore]
        public List<BoardBasisDto> BoardBasisList { get; set; }
    }
    public class BoardBasisDto : MasterDetailDto
    {
    }
}
