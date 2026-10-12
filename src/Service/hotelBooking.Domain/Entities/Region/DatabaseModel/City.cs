using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Region.DatabaseModel
{
    [Table("City", Schema = "Region")]
    public class City
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; protected set; }
        [MaxLength(100)]
        public string CityName { get; set; }

        [ForeignKey("StateId")]
        public State State { get; set; }
        public int StateId { get; set; }
        public int? TravelAffiliatesId { get; set; }
    }
}
