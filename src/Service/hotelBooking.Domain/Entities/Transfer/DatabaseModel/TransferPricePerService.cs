using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Transfer.DatabaseModel;

[Table("PricePerService", Schema = "Transfer")]
public class TransferPricePerService : EntityBase
{
    public bool IsForPackageAndQuotation { get; set; }
    public decimal? CostPrice { get; set; }
    public decimal? SellingPrice { get; set; }

    [ForeignKey("TransferVehicleTypeId")]
    public TransferVehicleType TransferVehicleType { get; set; }
    public Guid TransferVehicleTypeId { get; set; }

    [ForeignKey("TransferDetailPriceId")]
    public TransferDetailPrice TransferDetailPrice { get; set; }
    public Guid TransferDetailPriceId { get; set; }
}
