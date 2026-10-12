using hotelBooking.Domain.Entities.Region.DatabaseModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Hotel.DatbaseModel
{
    [Table("HotelAddress", Schema = "Hotel")]
    public class HotelAddress : EntityBase
    {
        public string? Zip { get; set; }
        [MaxLength(50)]
        public string? Latitude { get; set; }
        [MaxLength(50)]
        public string? Longitude { get; set; }
        [MaxLength(250)]
        public string? Area { get; set; }
        public string? DistanceFromAirport { get; set; }

        [ForeignKey("StateId")]
        public State? State { get; set; }
        public int StateId { get; set; }

        [ForeignKey("CountryId")]
        public Country Country { get; set; }
        public int CountryId { get; set; }

        public string City { get; set; } = string.Empty;
        public string AddressLine1 { get; set; } = string.Empty;
        public string? AddressLine2 { get; set; } = string.Empty;

        [ForeignKey("HotelDetailsId")]
        public required HotelDetails HotelDetails { get; set; }
        public Guid HotelDetailsId { get; set; }

    }
}
