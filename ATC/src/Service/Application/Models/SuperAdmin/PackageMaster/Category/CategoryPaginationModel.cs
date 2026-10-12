using Application.Models.Common;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.PackageMaster.Category;

public class CategoryPaginationModel
{
    public CategoryPaginationModel() => PaginationSetting = new PaginationModel();

    public PaginationModel PaginationSetting { get; set; }
    public string? Keyword { get; set; }
    public int ActiveStatus { get; set; }
    [JsonIgnore]
    public List<CategoryDto> DataList { get; set; }
}