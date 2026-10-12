using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Transfer.DatabaseModel;
[Table("PriceRange", Schema = "Transfer")]
public class TransferPriceRange : EntityBase
{
    public bool IsForPackageAndQuotation { get; set; }
    public int MinRange { get; set; }
    public int MaxRange { get; set; }

    public decimal? CostPerAdult { get; set; }
    public decimal? CostPerChild1 { get; set; }
    public decimal? CostPerChild2 { get; set; }
    public decimal? SellingPerAdult { get; set; }
    public decimal? SellingPerChild1 { get; set; }
    public decimal? SellingPerChild2 { get; set; }

    [ForeignKey("TransferVehicleTypeId")]
    public TransferVehicleType TransferVehicleType { get; set; }
    public Guid TransferVehicleTypeId { get; set; }

    [ForeignKey("TransferDetailPriceId")]
    public TransferDetailPrice TransferDetailPrice { get; set; }
    public Guid TransferDetailPriceId { get; set; }
}
