using hotelBooking.Domain.Entities.Settings.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.TravelPrologue
{
    [Table("InternalHotels", Schema = "Prologue")]
    public class InternalHotels : EntityBase
    {
        public string? HotelName { get; set; }
        public string TpHotelId { get; set; } = null!;

        [ForeignKey("HotelSupplierSettings")]
        public Guid HotelSupplierSettingsId { get; set; }
        public virtual HotelSupplierSettings HotelSupplierSettings { get; set; }
        public string? HotelBedId { get; set; }
    }
}
