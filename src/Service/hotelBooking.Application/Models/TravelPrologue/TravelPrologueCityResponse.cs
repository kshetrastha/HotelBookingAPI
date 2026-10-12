using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Models.TravelPrologue
{
    public class TravelPrologueCityResponse
    {
        public PrologueCity[]? Cities { get; set; }
        public bool IsSuccess { get; set; }
        public object? Error { get; set; }
    }
    public class PrologueCity
    {
        public int CityId { get; set; }
        public string CityName { get; set; } = string.Empty;
        public string? State { get; set; } = string.Empty;
        public string? CountryCode { get; set; }
    }
}
