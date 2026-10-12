using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Shared.Attributes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Region.DatabaseModel
{
    [Table("Country", Schema = "Region")]
    public class Country
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; protected set; }
        public required string CountryName { get; set; }
        [MaxLength(2)]
        public string? Alpha2Code { get; set; }
        [MaxLength(3)]
        public string? Alpha3Code { get; set; }
        public string? DialCode { get; set; }
        public string? Flag { get; set; }
        public string? Currency { get; set; }
        //[ForeignKey("ContinentId")]
        //public Continent Continent { get; set; }
        //public int ContinentId { get; set; }

        public bool EnableTravelAffiliate { get; set; }

        public virtual ICollection<State>? State { get; set; }
        [DisableCascadeDelete]
        public virtual ICollection<HotelAddress>? HotelAddress { get; set; }
    }
}
