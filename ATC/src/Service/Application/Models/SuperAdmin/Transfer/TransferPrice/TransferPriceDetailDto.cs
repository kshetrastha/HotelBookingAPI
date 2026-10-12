namespace Application.Models.SuperAdmin.Transfer.TransferPrice;

public class TransferPriceDetailDto : TransferDetailPriceCreateModel
{
    public Guid Id { get; set; }
}

public class TransferPriceWithVehicleTypeDto : TransferPriceCreateModelWithVehicleType
{
    public Guid Id { get; set; }
}

