using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Hotel.DatbaseModel
{
    [Table("PopularLandmark", Schema = "Hotel")]
    public class PopularLandmark : EntityBase
    {
        public int Type { get; set; }
        public string Name { get; set; }
        public double Distance { get; set; } //---> always in KM

        [ForeignKey("HotelDetailId")]
        public Guid? HotelDetailId { get; set; }
        public virtual HotelDetails? HotelDetail { get; set; }
    }
}
