using hotelBooking.Domain.Entities.Master.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Hotel.DatbaseModel
{
    [Table("HotelAmenities", Schema = "Hotel")]
    public class HotelAmenities : EntityBase
    {
        public bool IsProvided { get; set; }
        public bool IsPaid { get; set; }
        public double? Price { get; set; }

        [ForeignKey("HotelDetailsId")]
        public HotelDetails HotelDetails { get; set; }
        public Guid HotelDetailsId { get; set; }
        
        [ForeignKey("AmenitiesId")]
        public Amenities Amenities { get; set; }
        public Guid AmenitiesId { get; set; }
    }
}
