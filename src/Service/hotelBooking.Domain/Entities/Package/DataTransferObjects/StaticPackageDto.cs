namespace hotelBooking.Domain.Entities.Package.DataTransferObjects;
public class StaticPackageDto : StaticPackageCreateModel
{
    public Guid Id { get; set; }
    public bool IsActive { get; set; }
}
