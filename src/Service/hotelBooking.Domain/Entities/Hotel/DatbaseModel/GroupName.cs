using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Hotel.DatbaseModel
{
    [Table("GroupName", Schema = "Hotel")]
    public class GroupName : MasterEntityBase
    {
        [ForeignKey("HotelDetailsId")]
        public HotelDetails HotelDetails { get; set; }
        public Guid HotelDetailsId { get; set; }
        public virtual ICollection<CountryWiseGroup>? CountryWiseGroup { get; set; }

    }
}
