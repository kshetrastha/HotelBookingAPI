using hotelBooking.Domain.Entities.PackageMaster.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Transfer.DatabaseModel;

[Table("VehicleType ", Schema = "Transfer")]
public class TransferVehicleType : EntityBase
{
    [ForeignKey("TransferDetailId")]
    public TransferDetail TransferDetail { get; set; }
    public Guid TransferDetailId { get; set; }

    [ForeignKey("VehicleTypeId")]
    public VehicleType VehicleType { get; set; }
    public Guid VehicleTypeId { get; set; }
}
