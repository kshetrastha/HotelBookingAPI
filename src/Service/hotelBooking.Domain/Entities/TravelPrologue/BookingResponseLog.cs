using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Domain.Entities.TravelPrologue
{
    [Table("BookingResponseLog", Schema = "Prologue")]
    public class BookingResponseLog: EntityBase
    {
        public string? Reference { get; set; }
        public string ClientId { get; set; } = null!;
        public string Request { get; set; } = null!;
        public string? Response { get; set; }
        public string Status { get; set; } = null!;
        public string? BookingId { get; set; }
        public string? BookingRef { get; set; }
        public string? Currency { get; set; }    
        public Decimal TotalPrice { get; set; }
        public decimal CreditAfterBalance { get; set; }
        public string ? UniqueTxnId { get; set; }
        public string? ErrorMessage { get; set; }
        public string? BookingOrderId { get; set; } 
    }
}
