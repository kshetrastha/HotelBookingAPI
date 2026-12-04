namespace hotelBooking.Shared.TravelPrologueModel
{
    // Models for the Travel Prologue Pull API calls used by the Travel Affiliate sync.
    // Fields are nullable on purpose: the static content API returns null for many of them.

    #region GetHotelsContent (POST MSFHotelStaticData/GetHotelsContent)
    public class TPGetHotelsContentRequest
    {
        public string Token { get; set; } = string.Empty;
        public string[] TpHotelIds { get; set; } = Array.Empty<string>();
    }

    public class TPGetHotelsContentResponse
    {
        public List<TPHotelContent>? Hotels { get; set; }
        public bool IsSuccess { get; set; }
        public TPError? Error { get; set; }
    }

    public class TPHotelContent
    {
        public string TpHotelId { get; set; } = string.Empty;
        public string? HotelName { get; set; }
        public string? Telephone { get; set; }
        public string? CountryCode { get; set; }
        public string? CountryName { get; set; }
        public string? State { get; set; }
        public int? CityId { get; set; }
        public string? CityName { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public TPHotelContentAddress? Address { get; set; }
        public string? Description { get; set; }
        public double? StarRating { get; set; }
        public List<TPHotelContentImage>? HotelImages { get; set; }
    }

    public class TPHotelContentAddress
    {
        public string? Line { get; set; }
        public string? PostalCode { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
    }

    public class TPHotelContentImage
    {
        public string? Url { get; set; }
        public bool? IsHeroImage { get; set; }
    }
    #endregion

    #region GetHotelList (POST MSFHotels/GetHotelList) - up to 25 hotels per call
    public class TPGetHotelListRequest
    {
        public string Token { get; set; } = string.Empty;
        public string? SubToken { get; set; }
        public string[] TPHotelIds { get; set; } = Array.Empty<string>();
        public string CheckIn { get; set; } = string.Empty;
        public string CheckOut { get; set; } = string.Empty;
        public string RoomFormat { get; set; } = string.Empty;
        public string? Nationality { get; set; }
    }

    public class TPGetHotelListResponse
    {
        public List<TPHotelRate>? Hotels { get; set; }
        public bool IsSuccess { get; set; }
        public TPError? Error { get; set; }
    }

    public class TPHotelRate
    {
        public string TPHotelID { get; set; } = string.Empty;
        public string? HotelName { get; set; }
        public decimal TotalCostInclusive { get; set; }
        public string? Currency { get; set; }
        public DateTime? FreeCancellationDateTime { get; set; }
        public string? RoomId { get; set; }
        public string? RoomName { get; set; }
        public string? RatePlanCode { get; set; }
        public string? RateCode { get; set; }
        public string? RoomTypeCode { get; set; }
        public string? RoomType { get; set; }
        public bool IsBreakfastIncluded { get; set; }
        public bool OnRequest { get; set; }
        public double? StarRating { get; set; }
    }
    #endregion

    public class TPError
    {
        public string? Message { get; set; }
    }

    /// <summary>Settings for the Travel Affiliate (Travel Prologue) hotel/price sync and search.</summary>
    public sealed class TravelAffiliateSyncSettings
    {
        // Quartz cron expressions (seconds first). Full = cities + hotel list + content + prices.
        public string FullSyncCron { get; set; } = "0 0 1 * * ?";      // every day 01:00
        public string PriceSyncCron { get; set; } = "0 0 13 * * ?";    // every day 13:00

        // Sample stay used for the stored "starting from" price
        public int PriceCheckInDaysAhead { get; set; } = 30;
        public int PriceNights { get; set; } = 1;
        public int PriceAdults { get; set; } = 2;
        public string PriceNationality { get; set; } = "SG";

        public int ContentBatchSize { get; set; } = 50;
        public int PriceBatchSize { get; set; } = 25;           // API max is 25
        public int MaxParallelRequests { get; set; } = 4;
        public int MaxRetries { get; set; } = 2;

        // Per-record run items older than this are deleted at the end of every run. Run headers are kept.
        public int RunItemRetentionDays { get; set; } = 365;

        // Search: list hotels that have no stored price (shown as "Check availability")
        public bool ListHotelsWithoutPrice { get; set; } = false;
        // Search: latest check-in date allowed, in days from today
        public int MaxSearchDaysAhead { get; set; } = 365;
    }
}
