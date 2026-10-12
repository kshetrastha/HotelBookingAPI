using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.HotelModel;

namespace Application.Models.SuperAdmin.Destination.PopularDestination
{
    public class PopularDestinationDto
    {
        public Guid Id { get; set; }
        public int CountryId { get; set; }
        public string? Country { get; set; }
        public int StateId { get; set; }
        public string? State { get; set; }
        public bool IsActive { get; set; }
        public string ActiveText
        {
            get
            {
                return IsActive ? "Active" : "Inactive";
            }
        }
        public string ActiveClass
        {
            get
            {
                return IsActive ? "success" : "danger";
            }
        }
        public string Description { get; set; }
        public string Visiting { get; set; }
        public string CulturalExp { get; set; }
        public string Tips { get; set; }
        public string GettingThere { get; set; }
        public string TimeZone { get; set; }
        public string Currency { get; set; }
        public string? Conversion { get; set; }

        public List<FileDetailModel> FileList { get; set; } = new();
        public List<RegionDropdownModel> CountryList { get; set; } = new();
        public List<RegionDropdownModel> StateList { get; set; } = new();
        public List<LocalWeatherDto> LocalWeather { get; set; }
        public List<BestVisitTimeDto> BestVisitTime { get; set; }
        public List<IFormFile> Files { get; set; }
        public List<Guid>? DeletedFile { get; set; }
    }
}
