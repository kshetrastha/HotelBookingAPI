using hotelBooking.Domain.Entities.Destination.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Destination.DataTransferObjects
{
    public class BestVisitTimeDto
    {
        public Guid Id { get; set; }
        public int Month { get; set; }
        public string? Description { get; set; }
        public Guid PopularDestiationId { get; set; }
    }
}
