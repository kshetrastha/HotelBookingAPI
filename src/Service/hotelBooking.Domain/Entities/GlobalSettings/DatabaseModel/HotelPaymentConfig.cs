using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Shared.Enumerations.GlobalSettingEnumeration;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.GlobalSettings.DatabaseModel
{
    [Table("HotelPaymentConfig", Schema = "Setting")]
    public class HotelPaymentConfig : EntityBase
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string AccountNumber { get; set; }
        public SenangAccountType AccountType { get; set; }

        [ForeignKey("EBankCodeId")]
        public EBankCode EBankCode { get; set; } = default!;
        public Guid EBankCodeId { get; set; }

        [ForeignKey("HotelDetailsId")]
        public HotelDetails HotelDetails { get; set; } = default!;
        public Guid HotelDetailsId { get; set; }
    }
}
