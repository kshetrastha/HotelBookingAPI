using Application.Models.Common;
using Application.Models.SuperAdmin.Master.Common;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.Master.PhotoCategory
{
    public class PhotoCategoryPaginationModel
    {
        public PhotoCategoryPaginationModel() => PaginationSetting = new PaginationModel();

        public PaginationModel PaginationSetting { get; set; }
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
        [JsonIgnore]
        public List<PhotoCategoryDto> PhotoCategoryList { get; set; }
    }
    public class PhotoCategoryDto : MasterDetailDto
    {
    }
}
