using Application.Models.Common;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.PackageMaster.SubCategory;

public class SubCategoryPaginationModel
{
    public SubCategoryPaginationModel() => PaginationSetting = new PaginationModel();

    public PaginationModel PaginationSetting { get; set; }
    public string? Keyword { get; set; }
    public int ActiveStatus { get; set; }
    [JsonIgnore]
    public List<SubCategoryDto> DataList { get; set; }
}
