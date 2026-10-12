using hotelBooking.Domain.Entities.PackageMaster.DataTransferObjects;

namespace hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
public class TransferVehicleTypeDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public int MinPax { get; set; }
    public int MaxPax { get; set; }
    public List<PaxRangeDto> PaxRange { get; set; }
}
