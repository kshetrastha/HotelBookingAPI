using HotelBooking_Client.Models.Common;

namespace HotelBooking_Client.Models.Destination
{
    public class PopularDestinationDetailViewModel
    {
        public Guid Id { get; set; }
        public int CountryId { get; set; }
        public string? Country { get; set; }
        public int StateId { get; set; }
        public string? State { get; set; }

        public string Description { get; set; }
        public string Visiting { get; set; }
        public string CulturalExp { get; set; }
        public string Tips { get; set; }
        public string GettingThere { get; set; }
        public string TimeZone { get; set; }
        public string Currency { get; set; }
        public string? Conversion { get; set; }

        public List<FileDetailModel> FileList { get; set; } = new();
        public List<LocalWeatherViewModel> LocalWeather { get; set; }
        public List<BestVisitTimeViewModel> BestVisitTime { get; set; }
    }
}
