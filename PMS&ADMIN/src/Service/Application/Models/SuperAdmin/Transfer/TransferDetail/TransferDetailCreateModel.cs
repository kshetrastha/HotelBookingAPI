using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Models.SuperAdmin.Transfer.TransferDetail;

public class TransferDetailCreateModel
{
    public string Name { get; set; }
    public string Code { get; set; }

    public DateOnly SaleStartDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    public DateOnly SaleEndDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    public DateOnly TravelStart { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    public DateOnly TravelEnd { get; set; } = DateOnly.FromDateTime(DateTime.Now);

    public TimeOnly OperationFrom { get; set; }
    public TimeOnly OperationTo { get; set; }

    public int CutOffDuration { get; set; }
    public int DurationType { get; set; }

    public int MinAdt { get; set; }
    public int MaxAdt { get; set; }
    public int MinChld { get; set; }
    public int MaxChld { get; set; }

    public string OperationDays { get; set; }
    public string? Highlight { get; set; }
    public string? Description { get; set; }
    public string? ImportantNote { get; set; }
    public string? TermsAndCondition { get; set; }
    public string? Inclusion { get; set; }
    public string? Exclusion { get; set; }

    public Guid ProductCategoryId { get; set; }
    public Guid ProductSubCategoryId { get; set; }
    public int CityFromId { get; set; }
    public int CityToId { get; set; }

    public List<Guid> ZoneFromIds { get; set; }
    public List<Guid> ZoneToIds { get; set; }
    public List<Guid> VehicleTypeIds { get; set; }


    public List<SelectListItem> CategoryList { get; set; }
}
