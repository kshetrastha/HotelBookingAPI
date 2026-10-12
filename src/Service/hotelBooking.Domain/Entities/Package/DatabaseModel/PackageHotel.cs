using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Package.DatabaseModel;
[Table("Hotel", Schema = "Package")]
public class PackageHotel : EntityBase
{
    [ForeignKey("HotelDetailsId")]
    public HotelDetails HotelDetails { get; set; }
    public Guid HotelDetailsId { get; set; }

    [ForeignKey("StaticDetailId")]
    public StaticDetail StaticDetail { get; set; }
    public Guid StaticDetailId { get; set; }
}
