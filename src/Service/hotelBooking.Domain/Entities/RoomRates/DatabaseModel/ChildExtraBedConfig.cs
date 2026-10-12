using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.RoomRates.DatabaseModel
{
    [Table("ChildExtraBedConfig", Schema = "HotelRate")]
    public class ChildExtraBedConfig : EntityBase
    {
        public decimal? Charge { get; set; }
        public decimal? Markup { get; set; }
        public bool IsMarkupPercentage { get; set; }

        [ForeignKey("ExtraBedConfigId")]
        public ExtraBedConfig ExtraBedConfig { get; set; }
        public Guid ExtraBedConfigId { get; set; }

        [ForeignKey("ChildConfigId")]
        public ChildConfig ChildConfig { get; set; }
        public Guid ChildConfigId { get; set; }
    }
}
