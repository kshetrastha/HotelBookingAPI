using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Hotel.DatbaseModel
{
    [Table("HotelConfiguration", Schema = "Hotel")]
    public class HotelConfiguration : EntityBase
    {
        public int TotalStories { get; set; }
        public int? ChildAge { get; set; }
        public int? InfantAge { get; set; }
        public int? GroupNumber { get; set; }
        public bool IsAllowOverBooking { get; set; }
        [MaxLength(10)]
        public string HotelCurrency { get; set; }
        public string? SenangPayMerchantId { get; set; }

        public int TotalExtraBed { get; set; }

        [ForeignKey("HotelDetailsId")]
        public HotelDetails HotelDetails { get; set; } = default!;
        public Guid HotelDetailsId { get; set; }

        public virtual ICollection<HotelStories>? HotelStories { get; set; }
        public virtual ICollection<ChildConfig>? ChildConfig { get; set; }
    }
}
