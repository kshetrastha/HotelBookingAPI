using Application.Models.SuperAdmin.PackageMaster.VehicleType;

namespace Application.Models.SuperAdmin.Transfer.TransferDetail;

public class TransferVehicleTypeDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public int MinPax { get; set; }
    public int MaxPax { get; set; }
    public List<PaxRangeDto> PaxRange { get; set; }
}
