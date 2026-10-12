using hotelBooking.Domain.Entities.Master.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Hotel.DatbaseModel
{
    [Table("HotelFacilities", Schema = "Hotel")]
    public class HotelFacilities : EntityBase
    {
        public bool IsProvided { get; set; }
        public bool IsPaid { get; set; }
        public double? Price { get; set; }

        [ForeignKey("HotelDetailsId")]
        public HotelDetails HotelDetails { get; set; }
        public Guid HotelDetailsId { get; set; }

        [ForeignKey("FacilitiesId")]
        public Facilities Facilities { get; set; }
        public Guid FacilitiesId { get; set; }
    }
}
