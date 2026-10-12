using HotelBooking_Client.Models.Common;
using System.Text.Json.Serialization;

namespace HotelBooking_Client.Models.UserBooking
{
    public class UserBookingPaginationModel
    {
        public UserBookingPaginationModel() => PaginationSetting = new PaginationModel();
        public PaginationModel PaginationSetting { get; set; }
        public string UserId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool GetCurrentAppData { get; set; }
        [JsonIgnore]
        public List<BookingListDetailModel> DataList { get; set; }
    }
}
