using hotelBooking.Domain.Entities.Master.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Booking.DatabaseModel;

[Table("MealPlan", Schema = "Booking")]
public class BookingMeal : EntityBase
{
    [ForeignKey("MealTypeId")]
    public MealType MealType { get; set; } = default!;
    public Guid MealTypeId { get; set; }

    public bool IsSelected { get; set; }

    [ForeignKey("BookedRoomsId")]
    public BookedRooms BookedRooms { get; set; } = default!;
    public Guid BookedRoomsId { get; set; }
}
