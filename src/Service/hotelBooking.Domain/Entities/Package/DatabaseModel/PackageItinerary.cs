using hotelBooking.Domain.Entities.Media.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Package.DatabaseModel;

[Table("Itinerary", Schema = "Package")]
public class PackageItinerary : EntityBase
{
    public string? Description { get; set; }

    [ForeignKey("FileDetailId")]
    public FileDetail? FileDetail { get; set; }
    public Guid? FileDetailId { get; set; }

    [ForeignKey("StaticDetailId")]
    public StaticDetail StaticDetail { get; set; }
    public Guid StaticDetailId { get; set; }
}
