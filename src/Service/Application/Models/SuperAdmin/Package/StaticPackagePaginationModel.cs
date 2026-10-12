using Application.Models.Common;
using System.Text.Json.Serialization;

namespace Application.Models.SuperAdmin.Package;

public class StaticPackagePaginationModel
{
    public StaticPackagePaginationModel() => PaginationSetting = new PaginationModel();

    public PaginationModel PaginationSetting { get; set; }
    public string? Keyword { get; set; }
    public int ActiveStatus { get; set; }
    [JsonIgnore]
    public List<StaticPackageListDto> DataList { get; set; }
}

public class StaticPackageListDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }
    public int Days { get; set; }
    public int Night { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string CountryName { get; set; }
    public bool IsActive { get; set; }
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

