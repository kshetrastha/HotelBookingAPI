using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Enquiries.DatabaseModel
{
    [Table("Detail", Schema = "Enquiries")]
    public class TourEnquiries : EntityBase
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
    }
}
