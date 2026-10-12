namespace hotelBooking.Domain.Entities.PackageMaster.DataTransferObjects;
public class PaxRangeDto
{
    public Guid Id { get; set; }
    public Guid VehicleTypeId { get; set; }
    public string Name { get; set; }
    public int From { get; set; }
    public int To { get; set; }
}
