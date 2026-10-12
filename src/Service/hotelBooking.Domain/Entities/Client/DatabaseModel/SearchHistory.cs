using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Client.DatabaseModel
{
    [Table("SearchHistory", Schema = "Client")]
    public class SearchHistory : EntityBase
    {
        public string Keyword { get; set; }
        public Guid UserId { get; set; }
        public Guid? HotelId { get; set; }
        public DateOnly CheckInDate { get; set; }
        public DateOnly CheckOutDate { get; set; }
        public int Room { get; set; }
        public int Adult { get; set; }
        public int Child { get; set; }
    }
}
