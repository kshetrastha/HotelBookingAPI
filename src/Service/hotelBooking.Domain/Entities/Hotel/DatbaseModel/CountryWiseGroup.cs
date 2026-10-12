using hotelBooking.Domain.Entities.Region.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Hotel.DatbaseModel
{
    [Table("CountryWiseGroup", Schema = "Hotel")]

    public class CountryWiseGroup : EntityBase
    {
        [ForeignKey("GroupNameId")]
        public GroupName GroupName { get; set; }
        public Guid GroupNameId {  get; set; }  
        [ForeignKey("CountryId")]
        public Country Country { get; set; }
        public int CountryId { get; set; }
    }
}
