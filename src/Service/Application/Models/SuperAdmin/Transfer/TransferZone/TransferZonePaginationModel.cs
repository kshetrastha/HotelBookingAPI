using Application.Models.Common;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.Transfer.TransferZone;

public class TransferZonePaginationModel
{
    public TransferZonePaginationModel() => PaginationSetting = new PaginationModel();

    public PaginationModel PaginationSetting { get; set; }
    public string? Keyword { get; set; }

    [JsonIgnore]
    public List<TransferZoneDto> DataList { get; set; }
}
