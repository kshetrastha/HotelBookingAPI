using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.TravelPrologue
{
    [Table("BookingCancelLog", Schema = "Prologue")]

    public class BookingCancelLog : EntityBase
    {
        public string Request { get; set; } = null!;
        public string Response { get; set; } = null!;
        public Guid BookingOrderId { get; set; }

        public string BookinbRef { get; set; } = null!;
        public string ? CancellationNumber { get; set; }
        public string Status { get; set; } = null!;
    }
}
