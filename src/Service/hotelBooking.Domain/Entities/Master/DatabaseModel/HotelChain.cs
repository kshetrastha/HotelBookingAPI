using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Master.DatabaseModel
{
    [Table("HotelChain", Schema = "Master")]
    public class HotelChain : MasterEntityBase
    {
        public bool IsIndependent { get; set; }
        public virtual ICollection<HotelDetails>? HotelDetails { get; set; }
        public virtual ICollection<HotelSubChain>? HotelSubChain { get; set; }
    }
}
