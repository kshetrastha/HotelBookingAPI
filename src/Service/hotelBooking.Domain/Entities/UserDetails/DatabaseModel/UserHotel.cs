using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.UserDetails.DatabaseModel
{
    [Table("Hotel", Schema = "Users")]
    public class UserHotel : EntityBase
    {
        public Guid AspNetUserId { get; set; }

        [ForeignKey("HotelDetailsId")]
        public HotelDetails HotelDetails { get; set; }
        public Guid HotelDetailsId { get; set; }
    }
}
