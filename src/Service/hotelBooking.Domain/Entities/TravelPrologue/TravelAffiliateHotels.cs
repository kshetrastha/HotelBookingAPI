using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.TravelPrologue
{
    [Table("TravelAffiliateHotels", Schema = "Prologue")]
    [Index(nameof(TpHotelId))]
    [Index(nameof(TPCityId))]

    public class TravelAffiliateHotels : EntityBase
    {
        public string HotelName { get; set; }
        [MaxLength(100)]
        public string TpHotelId { get; set; }
        public string CountryName { get; set; }
        public int CountryId { get; set; }
        public string CityName { get; set; }
        public int CityId { get; set; }
        public int? TPCityId { get; set; }

        // ISO-2 country code as returned by Travel Prologue GetCities
        public string? TPCountryCode { get; set; }

        // last time this hotel was returned by GetHotels, and the sync run that saw it
        public DateTime? LastSeenAt { get; set; }
        public Guid? LastSyncRunId { get; set; }
    }
}
