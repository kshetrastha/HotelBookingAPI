using hotelBooking.Shared.Enumerations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Domain.Entities.Cregis.DatabaseEntity
{
    [Table("CregisPaymentRequest", Schema = "Payment")]
    public class CregisPaymentRequest : EntityBase
    {   

        public string ClientId { get; set; }       // tenant (if any)

        [MaxLength(128)]
        public string OrderId { get; set; } = null!; // unique

        [Column(TypeName = "decimal(18,2)")]
        public decimal RequestAmount { get; set; }

        [MaxLength(10)]
        public string OrderCurrency { get; set; } = "USD";

        [MaxLength(50)]
        public string? CregisId { get; set; }     // provider id

        [MaxLength(2000)]
        public string? CheckoutUrl { get; set; }

        [MaxLength(200)]
        public string? PaymentAddress { get; set; }

        [MaxLength(50)]
        public string ChainType { get; set; } = "AUTO";

        [Column(TypeName = "decimal(18,2)")]
        public decimal? ReceivedAmount { get; set; }

        [MaxLength(20)]
        public string? ReceivedCurrency { get; set; }

        [MaxLength(200)]
        public string? TxnId { get; set; }
        public decimal ValueInUSDT { get; set; } = 0m;
        public CregisStatus Status { get; set; } = CregisStatus.Pending;
        public string? Remarks { get; set; }
        public DateTime RequestDateUtc { get; set; } = DateTime.Now;
        public DateTime? UpdatedDateUtc { get; set; }
        public bool IsProcessed { get; set; }
        public DateTime? ProcessedAtUtc { get; set; }

        [Column(TypeName = "decimal(18,8)")]
        public decimal? TokenRate { get; set; }
        // primary Key: ID from BookingOrder
        public string? BookingRef { get; set; }
        public CregisBookingSource BookingSource { get; set; }

    }
}
