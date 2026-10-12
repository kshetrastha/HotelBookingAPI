using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Region.DatabaseModel
{
    [Table("State", Schema = "Region")]
    public class State
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; protected set; }
        public string Name { get; set; }
        public string? StateCode { get; set; }


        [ForeignKey("CountryId")]
        public Country Country { get; set; }
        public int CountryId { get; set; }

        public virtual ICollection<City>? City { get; set; }
    }

}
