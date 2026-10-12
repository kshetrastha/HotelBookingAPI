using hotelBooking.Domain.Entities.Region.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Forex
{
    [Table("CurrencyRate", Schema = "Forex")]
    public class CurrencyRate : EntityBase
    {
        public string Currency { get; set; } = null!;
        public decimal Rate { get; set; }
        public int? CountryId { get; set; }
        public Country? Country { get; set; }
    }
}
