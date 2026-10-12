using Application.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace Application.Models.SuperAdmin.Package;

public class StaticPackageCreateModel
{
    public string Name { get; set; }
    public string Code { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
    public DateTime StartDate { get; set; } = DateTime.Now;
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
    public DateTime EndDate { get; set; } = DateTime.Now;
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
    public DateTime SaleStartDate { get; set; } = DateTime.Now;
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
    public DateTime SaleEndDate { get; set; } = DateTime.Now;
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
    public DateTime TravelStart { get; set; } = DateTime.Now;
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
    public DateTime TravelEnd { get; set; } = DateTime.Now;
    public int Days { get; set; }
    public int Night { get; set; }
    public int MinAdt { get; set; }
    public int MaxAdt { get; set; }
    public int MinChld { get; set; }
    public int MaxChld { get; set; }
    public string OperationDays { get; set; }
    public string Highlight { get; set; }
    public string Description { get; set; }
    public string ImportantNote { get; set; }
    public string TermsAndCondition { get; set; }
    public string Inclusion { get; set; }
    public string Exclustion { get; set; }
    public int CountryId { get; set; }
    public List<int> CityId { get; set; }
    public string CountryName { get; set; } = string.Empty;
    public List<DestinationCreateUpdateModel> Destination { get; set; } = new();
    public List<RegionDropdownModel> CountryList { get; set; } = new();
    public List<RegionDropdownModel> CityList { get; set; } = new();
}

public class DestinationCreateUpdateModel
{
    public Guid Id { get; set; }
    public Guid StaticDetailId { get; set; }
    public int CityId { get; set; }
    public string CityName { get; set; } = string.Empty;
}