namespace hotelBooking.Domain.Entities.PackageMaster.DataTransferObjects;
public class VehicleTypeDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public int MinPax { get; set; }
    public int MaxPax { get; set; }
    public Guid ProductCategoryId { get; set; }
    public string ProductCategory { get; set; }
    public bool IsActive { get; set; }
    public List<PaxRangeDto> PaxRange { get; set; }
}
