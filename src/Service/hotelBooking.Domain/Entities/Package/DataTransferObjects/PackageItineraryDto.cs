namespace hotelBooking.Domain.Entities.Package.DataTransferObjects;
public class PackageItineraryDto
{
    public Guid Id { get; set; }
    public string Description { get; set; }
    public Guid FileDetailId { get; set; }
    public string FileURL { get; set; }
    public string Origin { get; set; }
    public Guid StaticDetailId { get; set; }
}
