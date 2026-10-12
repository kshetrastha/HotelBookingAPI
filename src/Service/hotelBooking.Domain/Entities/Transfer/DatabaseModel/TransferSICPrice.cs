using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Transfer.DatabaseModel;

[Table("SICPrice", Schema = "Transfer")]
public class TransferSICPrice : EntityBase
{
    public bool IsForPackageAndQuotation { get; set; }
    public decimal? CostPerAdult { get; set; }
    public decimal? CostPerChild { get; set; }
    public decimal? SellingPerAdult { get; set; }
    public decimal? SellingPerChild { get; set; }
    public decimal? Breakeven { get; set; }

    [ForeignKey("TransferVehicleTypeId")]
    public TransferVehicleType TransferVehicleType { get; set; }
    public Guid TransferVehicleTypeId { get; set; }

    [ForeignKey("TransferDetailPriceId")]
    public TransferDetailPrice TransferDetailPrice { get; set; }
    public Guid TransferDetailPriceId { get; set; }
}
