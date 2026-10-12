using hotelBooking.Domain.Entities.PackageMaster.DatabaseModel;
using hotelBooking.Domain.Entities.Region.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Transfer.DatabaseModel;

[Table("Detail", Schema = "Transfer")]
public class TransferDetail : EntityBase
{
    public string Name { get; set; }
    public string Code { get; set; }
    public DateOnly SaleStartDate { get; set; }
    public DateOnly SaleEndDate { get; set; }
    public DateOnly TravelStart { get; set; }
    public DateOnly TravelEnd { get; set; }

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

    [ForeignKey("ProductCategoryId")]
    public ProductCategory ProductCategory { get; set; }
    public Guid ProductCategoryId { get; set; }

    [ForeignKey("ProductSubCategoryId")]
    public ProductSubCategory ProductSubCategory { get; set; }
    public Guid ProductSubCategoryId { get; set; }

    [ForeignKey("CityFromId")]
    public City CityFrom { get; set; }
    public int CityFromId { get; set; }

    [ForeignKey("CityToId")]
    public City CityTo { get; set; }
    public int CityToId { get; set; }

    public virtual ICollection<TransferVehicleType> VehicleType { get; set; }
    public virtual ICollection<TransferDetailZone> TransferDetailZone { get; set; }
    public virtual ICollection<TransferDetailPrice> TransferDetailPrice { get; set; }
}
