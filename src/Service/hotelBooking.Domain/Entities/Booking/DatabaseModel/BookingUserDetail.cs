using hotelBooking.Domain.Entities.Client.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Booking.DatabaseModel;

[Table("UserDetail", Schema = "Booking")]
public class BookingUserDetail : EntityBase
{
    public string FullName { get; set; } = default!;
    public string Country { get; set; } = default!;

    [ForeignKey("BookedRoomDetailId")]
    public BookedRoomDetail BookedRoomDetail { get; set; } = default!;
    public Guid BookedRoomDetailId { get; set; }

    [NotMapped]
    public virtual ICollection<ContactPersonDocument>? DocumentList { get; set; }

    public static BookingUserDetail Create(string fullName, string country)
    {
        return new BookingUserDetail
        {
            Id = Guid.NewGuid(),
            FullName = fullName,
            Country = country,
            DocumentList = new List<ContactPersonDocument>()
        };
    }
}
