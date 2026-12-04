using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.TravelPrologue
{
    /// <summary>
    /// Cheapest rate per room type for a Travel Affiliate hotel, captured by the price sync
    /// (GetHotelList, sample stay: 2 adults / 1 room / 1 night). Replaced for a hotel on every successful price sync.
    /// Not an EntityBase on purpose: written in bulk by the scheduler without audit trail rows.
    /// </summary>
    [Table("TravelAffiliateHotelRoomPrices", Schema = "Prologue")]
    [Index(nameof(TpHotelId))]
    public class TravelAffiliateHotelRoomPrice
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [MaxLength(100)]
        public string TpHotelId { get; set; } = null!;

        // room category id / name from TP (e.g. "Superior Room")
        [MaxLength(100)]
        public string? RoomId { get; set; }
        public string? RoomName { get; set; }

        // bed type (e.g. "Twin") from TP
        [MaxLength(50)]
        public string? RoomTypeCode { get; set; }
        public string? RoomType { get; set; }

        [MaxLength(100)]
        public string? RatePlanCode { get; set; }
        public string? RateCode { get; set; }

        public bool IsBreakfastIncluded { get; set; }
        public bool OnRequest { get; set; }
        public DateTime? FreeCancellationDateTime { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        [MaxLength(10)]
        public string? Currency { get; set; }

        [Column(TypeName = "date")]
        public DateTime CheckIn { get; set; }
        [Column(TypeName = "date")]
        public DateTime CheckOut { get; set; }
        public int Adults { get; set; }
        public int Rooms { get; set; }

        public Guid? SyncRunId { get; set; }
        public DateTime SyncedAt { get; set; }
    }
}
