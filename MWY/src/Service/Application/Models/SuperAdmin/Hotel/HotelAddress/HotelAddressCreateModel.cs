using Application.Models.Common;

namespace Application.Models.SuperAdmin.Hotel.HotelAddress
{
    public class HotelAddressCreateModel
    {
        public Guid Id { get; set; }
        public int StateId { get; set; }
        public string? Zip { get; set; }
        public string? Latitude { get; set; }
        public string? Longitude { get; set; }
        public string? Area { get; set; }
        public string? DistanceFromAirport { get; set; }
        public int CountryId { get; set; }
        public string City { get; set; }
        public string AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public Guid HotelDetailsId { get; set; }
        public bool IsActive { get; set; }
        public List<RegionDropdownModel> CountryList { get; set; } = new List<RegionDropdownModel>();
        public List<RegionDropdownModel> StateList { get; set; } = new List<RegionDropdownModel>();
    }
}
