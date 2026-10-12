using Application.Models.Common;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.PackageMaster.Activity;

public class ActivityPaginationModel
{
    public ActivityPaginationModel() => PaginationSetting = new PaginationModel();

    public PaginationModel PaginationSetting { get; set; }
    public string? Keyword { get; set; }
    public int ActiveStatus { get; set; }
    [JsonIgnore]
    public List<ActivityDto> DataList { get; set; }
}
