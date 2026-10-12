namespace Application.Models.SuperAdmin.Package;

public class PackageHotelCreateUpdateModel
{
    public Guid PackageId { get; set; }
    public List<Guid> HotelDetailIds { get; set; }
}
