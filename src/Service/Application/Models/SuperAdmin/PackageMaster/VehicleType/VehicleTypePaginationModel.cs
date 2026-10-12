using Application.Models.Common;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.PackageMaster.VehicleType;

public class VehicleTypePaginationModel
{
    public VehicleTypePaginationModel() => PaginationSetting = new PaginationModel();

    public PaginationModel PaginationSetting { get; set; }
    public string? Keyword { get; set; }
    public int ActiveStatus { get; set; }
    [JsonIgnore]
    public List<VehicleTypeDto> DataList { get; set; }
}
