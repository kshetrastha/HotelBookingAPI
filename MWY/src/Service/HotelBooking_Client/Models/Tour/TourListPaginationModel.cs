using HotelBooking_Client.Models.Common;
using HotelBooking_Client.Models.UserBooking;
using System.Text.Json.Serialization;

namespace HotelBooking_Client.Models.Tour
{
    public class TourListPaginationModel
    {
        public PaginationModel PaginationSetting { get; set; } = new PaginationModel();
        public string? Keyword { get; set; }
        [JsonIgnore]
        public List<TourListModel> DataList { get; set; }
    }
}
