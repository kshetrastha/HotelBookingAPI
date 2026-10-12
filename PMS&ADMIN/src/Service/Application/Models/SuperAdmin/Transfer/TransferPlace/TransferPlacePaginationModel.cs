using Application.Models.Common;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.Transfer.TransferPlace;

public class TransferPlacePaginationModel
{
    public TransferPlacePaginationModel() => PaginationSetting = new PaginationModel();

    public PaginationModel PaginationSetting { get; set; }
    public string? Keyword { get; set; }

    [JsonIgnore]
    public List<TransferPlaceDto> DataList { get; set; }
}
