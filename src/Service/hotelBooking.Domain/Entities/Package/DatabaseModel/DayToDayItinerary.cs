using hotelBooking.Domain.Entities.Media.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Package.DatabaseModel;

[Table("DayToDayItinerary", Schema = "Package")]
public class DayToDayItinerary : EntityBase
{
    public int Days { get; set; }
    public string Info { get; set; }
    public bool HasLunch { get; set; }
    public bool HasBreakfast { get; set; }
    public bool HasDinner { get; set; }

    [ForeignKey("StaticDetailId")]
    public StaticDetail StaticDetail { get; set; }
    public Guid StaticDetailId { get; set; }

    [ForeignKey("FileDetailId")]
    public FileDetail? FileDetail { get; set; }
    public Guid? FileDetailId { get; set; }
}
