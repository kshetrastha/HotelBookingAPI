using hotelBooking.Shared.Enumerations;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Policy;

namespace hotelBooking.Domain.Entities.Cregis.DatabaseEntity
{
    [Table("CregisPaymentLog", Schema = "Payment")]
    public class CregisPaymentLog : EntityBase
    {

        public Guid RequestId { get; set; }
        // primary Key: ID from BookingOrder
        public string BookingRef { get; set; } = null!;


        public CregisLogType LogType { get; set; }

        [MaxLength(2000)]
        public string? Url { get; set; }

        public int? HttpStatusCode { get; set; }

        public string? RequestJson { get; set; }
        public string? ResponseJson { get; set; }

        [MaxLength(2000)]
        public string? Note { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.Now;
    }
}
