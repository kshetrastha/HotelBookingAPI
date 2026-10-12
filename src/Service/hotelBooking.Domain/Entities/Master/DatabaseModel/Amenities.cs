using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Master.DatabaseModel
{
    [Table("Amenities", Schema = "Master")]
    public class Amenities : MasterEntityBase
    {
        public virtual ICollection<HotelAmenities>? HotelAmenities { get; set; }
    }
}
