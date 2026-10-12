using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace hotelBooking.Shared.TravelPrologueModel
{
    public class GetCityRequestModel
    {
        public string Token { get; set; }
        public string CountryCode { get; set; }
    }

    public class City
    {
        [JsonPropertyName("CityId")]
        public int CityId { get; set; }

        [JsonPropertyName("CityName")]
        public string CityName { get; set; } = string.Empty;

        [JsonPropertyName("State")]
        public string? State { get; set; }

        [JsonPropertyName("CountryCode")]
        public string CountryCode { get; set; } = string.Empty;
    }

    public class CitiesResponse
    {
        [JsonPropertyName("Cities")]
        public List<City> Cities { get; set; } = new();

        [JsonPropertyName("IsSuccess")]
        public bool IsSuccess { get; set; }

        [JsonPropertyName("Error")]
        public string? Error { get; set; }

    }
}
