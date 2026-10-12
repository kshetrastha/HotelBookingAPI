using hotelBooking.Domain.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Package.DatabaseModel;

[Table("ContactPerson", Schema = "Package")]
public class PackageContactPerson : EntityBase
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

    [ForeignKey("PackageBookingId")]
    public PackageBooking PackageBooking { get; set; } = default!;
    public Guid PackageBookingId { get; set; }    
}
