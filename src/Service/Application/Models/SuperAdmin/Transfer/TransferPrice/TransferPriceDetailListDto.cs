using Application.Models.SuperAdmin.Transfer.TransferDetail;

namespace Application.Models.SuperAdmin.Transfer.TransferPrice;

public class TransferPriceDetailListDto
{
    public Guid Id { get; set; }
    public List<TransferPriceDetailDto>? PriceList { get; set; }
    public List<TransferVehicleTypeDto>? VehicleList { get; set; }
}
