using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.TravelPrologue
{
    /// <summary>
    /// One row per record touched by a sync run: each city, hotel, content and price write (or failure).
    /// </summary>
    [Table("TravelAffiliateSyncRunItem", Schema = "Prologue")]
    [Index(nameof(SyncRunId), nameof(Step), nameof(Action))]
    [Index(nameof(TpHotelId))]
    [Index(nameof(CreatedAt))]
    public class TravelAffiliateSyncRunItem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        public Guid SyncRunId { get; set; }
        public DateTime CreatedAt { get; set; }

        // Cities | HotelList | Content | Price | Cleanup
        [MaxLength(20)]
        public string Step { get; set; } = null!;
        // Inserted | Updated | Unchanged | Deactivated | Saved | NoRates | Failed | Skipped
        [MaxLength(20)]
        public string Action { get; set; } = null!;

        [MaxLength(10)]
        public string? CountryCode { get; set; }
        public int? TPCityId { get; set; }
        [MaxLength(200)]
        public string? CityName { get; set; }
        [MaxLength(100)]
        public string? TpHotelId { get; set; }
        [MaxLength(300)]
        public string? HotelName { get; set; }

        // e.g. price saved, number of room types, error message
        public string? Message { get; set; }
        public int? HttpStatus { get; set; }
        public int? DurationMs { get; set; }
    }
}
