using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Client.DatabaseModel
{
    [Table("ContactPerson", Schema = "Client")]
    public class ContactPerson : EntityBase
    {
        public Guid? UserId { get; set; }
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public string AddressLine1 { get; set; } = default!;
        public string? AddressLine2 { get; set; } = default!;
        public string State { get; set; } = default!;
        public string ZipCode { get; set; } = default!;
        public string? SpecialRequests { get; set; } = default!;

        public Guid BookingDetailId { get; set; }

        [NotMapped]
        public virtual ICollection<ContactPersonDocument>? DocumentList { get; set; }
    }
}
