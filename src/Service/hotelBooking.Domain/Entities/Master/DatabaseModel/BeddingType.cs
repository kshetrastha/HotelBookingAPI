using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Master.DatabaseModel
{
    [Table("BeddingType", Schema = "Master")]
    public class BeddingType : MasterEntityBase
    {
        public virtual ICollection<HotelBeddingType>? HotelBeddingType { get; set; }
    }
}
