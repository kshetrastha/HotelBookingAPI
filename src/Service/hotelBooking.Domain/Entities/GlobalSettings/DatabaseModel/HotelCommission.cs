using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.GlobalSettings.DatabaseModel
{
    [Table("HotelCommission", Schema = "Setting")]
    public class HotelCommission : EntityBase
    {
        [ForeignKey("HotelDetailsId")]
        public HotelDetails HotelDetails { get; set; } = default!;
        public Guid HotelDetailsId { get; set; }
        public decimal CommissionPercentage { get; set; }
    }
}
