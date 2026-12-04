using Application.Models.Common;

namespace Application.Models.SuperAdmin.GlobalSetting.TravelAffiliateSync
{
    public class TravelAffiliateSyncPageModel<T>
    {
        public List<T> Items { get; set; } = new();
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
    }

    public class TravelAffiliateSyncRunModel
    {
        public Guid Id { get; set; }
        public string JobName { get; set; } = string.Empty;
        public string TriggerSource { get; set; } = string.Empty;
        public Guid? TriggeredBy { get; set; }
        public string? TriggeredByName { get; set; }
        public string Scope { get; set; } = string.Empty;
        public string? CountryIds { get; set; }
        public string? CountryCodes { get; set; }
        public int? TPCityId { get; set; }
        public string Steps { get; set; } = string.Empty;
        public string? MachineName { get; set; }
        public string? FireInstanceId { get; set; }
        public DateTime QueuedAt { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? FinishedAt { get; set; }
        public long? DurationMs { get; set; }
        public string Status { get; set; } = string.Empty;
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

        public string Duration => DurationMs.HasValue ? TimeSpan.FromMilliseconds(DurationMs.Value).ToString(@"hh\:mm\:ss") : "-";
        public bool IsActive => Status == "Queued" || Status == "Running";
        public string StatusCss => Status switch
        {
            "Success" => "bg-success",
            "PartialSuccess" => "bg-warning",
            "Failed" => "bg-danger",
            "Cancelled" => "bg-secondary",
            "Running" => "bg-info",
            _ => "bg-light text-dark"
        };
    }

    public class TravelAffiliateSyncItemSummaryModel
    {
        public string Step { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class TravelAffiliateSyncRunDetailModel
    {
        public TravelAffiliateSyncRunModel Run { get; set; } = new();
        public List<TravelAffiliateSyncItemSummaryModel> Summary { get; set; } = new();
    }

    public class TravelAffiliateSyncItemModel
    {
        public long Id { get; set; }
        public Guid SyncRunId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Step { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string? CountryCode { get; set; }
        public int? TPCityId { get; set; }
        public string? CityName { get; set; }
        public string? TpHotelId { get; set; }
        public string? HotelName { get; set; }
        public string? Message { get; set; }
        public int? HttpStatus { get; set; }
        public int? DurationMs { get; set; }
    }

    public class TravelAffiliateSyncRunFilter
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string? Status { get; set; }
        public string? TriggerSource { get; set; }
    }

    public class TravelAffiliateSyncItemFilter
    {
        public Guid RunId { get; set; }
        public string? Step { get; set; }
        public string? Action { get; set; }
        public string? Search { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 50;
    }

    public class StartTravelAffiliateSyncModel
    {
        // All | Country
        public string Scope { get; set; } = "All";
        public List<int> CountryIds { get; set; } = new();
        public List<string> Steps { get; set; } = new();
    }

    public class TravelAffiliateSyncIndexModel
    {
        public List<RegionDropdownModel> Countries { get; set; } = new();
        public TravelAffiliateSyncPageModel<TravelAffiliateSyncRunModel> Runs { get; set; } = new();
    }

    public class TravelAffiliateSyncItemsViewModel
    {
        public TravelAffiliateSyncItemFilter Filter { get; set; } = new();
        public TravelAffiliateSyncPageModel<TravelAffiliateSyncItemModel> Page { get; set; } = new();
    }
}
