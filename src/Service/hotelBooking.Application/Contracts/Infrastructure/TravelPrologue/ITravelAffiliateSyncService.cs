using hotelBooking.Domain.Entities.TravelPrologue;

namespace hotelBooking.Application.Contracts.Infrastructure.TravelPrologue
{
    public static class TravelAffiliateSyncStep
    {
        public const string Cities = "Cities";
        public const string HotelList = "HotelList";
        public const string Content = "Content";
        public const string Price = "Price";
        public const string Cleanup = "Cleanup";

        public static readonly string[] All = { Cities, HotelList, Content, Price };
        public static readonly string[] PriceOnly = { Price };

        public static List<string> Normalize(IEnumerable<string>? steps)
        {
            var valid = All.ToList();
            var list = (steps ?? Array.Empty<string>())
                .Select(s => valid.FirstOrDefault(v => v.Equals(s?.Trim(), StringComparison.OrdinalIgnoreCase)))
                .Where(s => s != null)
                .Select(s => s!)
                .Distinct()
                .ToList();
            return list.Count == 0 ? All.ToList() : valid.Where(list.Contains).ToList();
        }
    }

    public static class TravelAffiliateSyncScope
    {
        public const string All = "All";
        public const string Country = "Country";
        public const string City = "City";
    }

    public static class TravelAffiliateSyncStatus
    {
        public const string Queued = "Queued";
        public const string Running = "Running";
        public const string Success = "Success";
        public const string PartialSuccess = "PartialSuccess";
        public const string Failed = "Failed";
        public const string Cancelled = "Cancelled";
    }

    public static class TravelAffiliateSyncJobKeys
    {
        // full sync (cities, hotel list, content, prices) - nightly cron + manual runs
        public const string FullSync = "TravelAffiliateSyncJob";
        // prices only - cron
        public const string PriceSync = "TravelAffiliatePriceSyncJob";
    }

    public class TravelAffiliateSyncRequest
    {
        public string JobName { get; set; } = TravelAffiliateSyncJobKeys.FullSync;
        public string Scope { get; set; } = TravelAffiliateSyncScope.All;
        public List<int> CountryIds { get; set; } = new();
        public int? TPCityId { get; set; }
        public List<string> Steps { get; set; } = TravelAffiliateSyncStep.All.ToList();
        public string TriggerSource { get; set; } = "Manual";
        public Guid? TriggeredBy { get; set; }
        public string? TriggeredByName { get; set; }
    }

    public interface ITravelAffiliateSyncService
    {
        /// <summary>Creates the run record (status Queued). The Quartz job executes it.</summary>
        Task<TravelAffiliateSyncRun> QueueRunAsync(TravelAffiliateSyncRequest request, CancellationToken cancellationToken = default);

        /// <summary>Executes a queued run: fetches from Travel Prologue and stores hotels, content and prices, logging every record.</summary>
        Task ExecuteRunAsync(Guid runId, string? fireInstanceId, CancellationToken cancellationToken = default);
    }
}
