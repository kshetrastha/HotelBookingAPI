namespace Application.Models.SuperAdmin.Package;

public class PackageItineraryDto
{
    public Guid Id { get; set; }
    public string Description { get; set; }
    public Guid FileDetailId { get; set; }
    public string FileURL { get; set; }
    public string Origin { get; set; }
    public Guid StaticDetailId { get; set; }
    public IFormFile? File { get; set; }
}
