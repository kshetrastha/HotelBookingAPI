namespace Application.Models.SuperAdmin.Package;

public class CreateUpdateItineraryModel
{
    public Guid Id { get; set; }
    public string Description { get; set; }
    public Guid FileDetailId { get; set; }
    public Guid StaticDetailId { get; set; }
}
