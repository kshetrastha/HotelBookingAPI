using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Domain.Entities.TravelPrologue
{
    [Table("TravelAffiliateHotelDetails", Schema = "Prologue")]
    [Index(nameof(TpHotelId))]
    [Index(nameof(TPCityId), nameof(MinPrice))]
    public class TravelAffiliateHotelDetails : EntityBase
    {
        [MaxLength(100)]
        public string TpHotelId { get; set; }
        public string HotelName { get; set; }
        public string? Description { get; set; }
        public string? Address { get; set; }
        public string? PostalCode { get; set; }
        public string? Telephone { get; set; }
        public string? TPCountryCode { get; set; }
        [Column(TypeName = "decimal(18,6)")]
        public decimal Latitude { get; set; }
        [Column(TypeName = "decimal(18,6)")]
        public decimal Longitude { get; set; }
        public string? StarRating { get; set; }
        public string CityName { get; set; }
        public int CityId { get; set; }
        public int? TPCityId { get; set; }
        public string CountryName { get; set; }
        public int CountryId { get; set; }
        public string? ImagesJson { get; set; }
        public string? RawContentJson { get; set; }

        // indicative price snapshot taken during sync: cheapest of the per-room-type prices in
        // TravelAffiliateHotelRoomPrices (2 adults / 1 room / 1 night, check-in N days ahead)
        [Column(TypeName = "decimal(18,2)")]
        public decimal? MinPrice { get; set; }
        public string? PriceCurrency { get; set; }
        public DateTime? PriceCheckIn { get; set; }
        public DateTime? PriceCheckOut { get; set; }
        public string? PriceInfoJson { get; set; }
        public string? MinPriceRoomName { get; set; }
        public int? PriceAdults { get; set; }

        public DateTime? ContentSyncedAt { get; set; }
        public DateTime? PriceSyncedAt { get; set; }
        public DateTime LastSyncedDate { get; set; }
    }
}
