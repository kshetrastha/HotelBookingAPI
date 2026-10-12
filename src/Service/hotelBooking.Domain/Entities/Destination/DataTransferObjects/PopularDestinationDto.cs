using hotelBooking.Shared.CommonModel;

namespace hotelBooking.Domain.Entities.Destination.DataTransferObjects
{
    public class PopularDestinationDto
    {
        public Guid Id { get; set; }
        public int CountryId { get; set; }
        public string? Country { get; set; }
        public int StateId { get; set; }
        public string? State { get; set; }
        public required string Description { get; set; }
        public required string Visiting { get; set; }
        public required string CulturalExp { get; set; }
        public required string Tips { get; set; }
        public required string GettingThere { get; set; }
        public required string TimeZone { get; set; }
        public required string Currency { get; set; }
        public string? Conversion { get; set; }

        public List<FileDetailDto> FileList { get; set; } = new();
        public List<LocalWeatherDto> LocalWeather { get; set; } = new();
        public List<BestVisitTimeDto> BestVisitTime { get; set; } = new();
    }
}
