using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Master.DatabaseModel
{
    [Table("Property", Schema = "Master")]
    public class Property : MasterEntityBase
    {
        public virtual ICollection<HotelDetails>? HotelDetails { get; set; }
    }
}
