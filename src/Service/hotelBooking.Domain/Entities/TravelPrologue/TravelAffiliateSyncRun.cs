using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.TravelPrologue
{
    /// <summary>
    /// One row per Travel Affiliate sync run (scheduled or manual): when it ran, where (machine),
    /// how (trigger, scope, steps), who started it, its outcome and its counters.
    /// Every record it touched is in <see cref="TravelAffiliateSyncRunItem"/>.
    /// </summary>
    [Table("TravelAffiliateSyncRun", Schema = "Prologue")]
    [Index(nameof(StartedAt))]
    [Index(nameof(Status))]
    public class TravelAffiliateSyncRun
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        // Quartz job key that executed the run
        [MaxLength(100)]
        public string JobName { get; set; } = null!;
        // Cron | Manual
        [MaxLength(20)]
        public string TriggerSource { get; set; } = null!;
        public Guid? TriggeredBy { get; set; }
        [MaxLength(256)]
        public string? TriggeredByName { get; set; }

        // All | Country | City
        [MaxLength(20)]
        public string Scope { get; set; } = null!;
        // comma separated Region.Country ids / ISO-2 codes covered by the run
        public string? CountryIds { get; set; }
        public string? CountryCodes { get; set; }
        public int? TPCityId { get; set; }
        // comma separated: Cities,HotelList,Content,Price
        [MaxLength(100)]
        public string Steps { get; set; } = null!;

        [MaxLength(100)]
        public string? MachineName { get; set; }
        [MaxLength(100)]
        public string? FireInstanceId { get; set; }

        public DateTime QueuedAt { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? FinishedAt { get; set; }
        public long? DurationMs { get; set; }

        // Queued | Running | Success | PartialSuccess | Failed | Cancelled
        [MaxLength(20)]
        public string Status { get; set; } = null!;
        [MaxLength(50)]
        public string? CurrentStep { get; set; }
        public string? ProgressMessage { get; set; }

        public int CountriesProcessed { get; set; }
        public int CitiesFetched { get; set; }
        public int CitiesAdded { get; set; }
        public int CitiesUpdated { get; set; }
        public int CitiesFailed { get; set; }

        public int HotelsFetched { get; set; }
        public int HotelsInserted { get; set; }
        public int HotelsUpdated { get; set; }
        public int HotelsDeactivated { get; set; }

        public int ContentSaved { get; set; }
        public int ContentFailed { get; set; }

        public int HotelsPriced { get; set; }
        public int HotelsWithoutRates { get; set; }
        public int PriceRowsSaved { get; set; }
        public int PricesFailed { get; set; }

        public int ApiCalls { get; set; }
        public int ApiFailures { get; set; }
        public int ErrorCount { get; set; }
        public string? ErrorSummary { get; set; }
    }
}
