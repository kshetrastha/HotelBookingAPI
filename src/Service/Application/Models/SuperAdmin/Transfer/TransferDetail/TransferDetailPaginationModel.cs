using Application.Models.Common;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.Transfer.TransferDetail;

public class TransferDetailPaginationModel
{
    public TransferDetailPaginationModel() => PaginationSetting = new PaginationModel();

    public PaginationModel PaginationSetting { get; set; }
    public string? Keyword { get; set; }

    [JsonIgnore]
    public List<TransferDetalListDto> DataList { get; set; }
}

public class TransferDetalListDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }

    public DateOnly SaleStartDate { get; set; }
    public DateOnly SaleEndDate { get; set; }
    public DateOnly TravelStart { get; set; }
    public DateOnly TravelEnd { get; set; }

    public string CityFromName { get; set; }
    public string CityToName { get; set; }
    public bool IsActive { get; set; }
    public string Destination
    {
        get{
            return $"{CityFromName} - {CityToName}";
        }
    }
    public string ActiveClass
    {
        get
        {
            return IsActive ? "success" : "danger";
        }
    }
    public string ActiveText
    {
        get
        {
            return IsActive ? "Active" : "Inactive";
        }
    }
}
