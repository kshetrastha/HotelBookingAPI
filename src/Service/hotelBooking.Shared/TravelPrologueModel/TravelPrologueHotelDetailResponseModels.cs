using System.Text.Json;
using System.Text.Json.Serialization;

namespace hotelBooking.Shared.TravelPrologueModel
{
    public sealed class TravelPrologueHotelDetailApiResponse
    {
        [JsonPropertyName("data")]
        public string Data { get; set; } = string.Empty;

        [JsonExtensionData]
        public Dictionary<string, JsonElement>? AdditionalFields { get; set; }
    }

    public sealed class TravelPrologueHotelDetailData
    {
        public string CachekeyValue { get; set; } = string.Empty;
        public string CheckIn { get; set; } = string.Empty;
        public string CheckOut { get; set; } = string.Empty;
        public string RoomFormat { get; set; } = string.Empty;
        public int Adults { get; set; }
        public int Childs { get; set; }
        public int Rooms { get; set; }
        public string Currency { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public string HotelID { get; set; } = string.Empty;
        public string TpHotelID { get; set; } = string.Empty;
        public string HotelName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string HotelMessage { get; set; } = string.Empty;
        public string city { get; set; } = string.Empty;
        public decimal latitude { get; set; }
        public decimal longitude { get; set; }
        public string street1 { get; set; } = string.Empty;
        public string? postalCode { get; set; } = string.Empty;
        public string StarRating { get; set; } = string.Empty;
        public int NoOfNights { get; set; } 
        public float TotalCost { get; set; } 
        public float TotalCostInclusive { get; set; } 
        public List<TravelPrologueHotelImage> LstHotelImages { get; set; } = new();
        public List<TravelPrologueRoomGroup> LstRooms { get; set; } = new();

        [JsonExtensionData]
        public Dictionary<string, JsonElement>? AdditionalFields { get; set; }
        public bool IsChariot { get; set; }
    }

    public sealed class TravelPrologueHotelImage
    {
        public string? Title { get; set; }
        public string URL { get; set; } = string.Empty;
    }

    public sealed class TravelPrologueRoomGroup
    {
        public List<TravelPrologueRoomDetail> LstRoomDetails { get; set; } = new();
    }

    public sealed class TravelPrologueRoomDetail
    {
        public string? Id { get; set; }
        public string CachekeyValue { get; set; } = string.Empty;
        public string HotelID { get; set; } = string.Empty;
        public string TpHotelId { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string TypeValue { get; set; } = string.Empty;
        public string TypeCode { get; set; } = string.Empty;
        public string RoomTypeCode { get; set; } = string.Empty;
        public string RoomCategoryCode { get; set; } = string.Empty;
        public string RoomType { get; set; } = string.Empty;
        public string RoomCategory { get; set; } = string.Empty;
        public string RatePlanCode { get; set; } = string.Empty;
        public string? Location { get; set; }
        public string RoomCode { get; set; } = string.Empty;
        public string RateType { get; set; } = string.Empty;
        public string Key { get; set; } = string.Empty;
        public decimal Taxes { get; set; }
        public decimal DistributorFee { get; set; }
        public decimal AverageNightlyStrikeRate { get; set; }
        public decimal TotalStrikeRate { get; set; }
        public decimal TotalCostInclusive { get; set; }
        public decimal Fee { get; set; }
        public decimal BookingFee { get; set; }
        public decimal CheckoutFee { get; set; }
        public string Link { get; set; } = string.Empty;
        public int RoomNo { get; set; }
        public decimal AverageNightlyRate { get; set; }
        public decimal TotalCost { get; set; }
        public string? ChargeablesText { get; set; }
        public string PromotionText { get; set; } = string.Empty;
        public string PromoCode { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string? HotelCode { get; set; }
        public bool FreeCancellable { get; set; }
        public string? breakfast_type { get; set; }
        public bool isbreakfast { get; set; }
        public bool HasFreeInternet { get; set; }
        public string? Board { get; set; }
        public string? CancellUpto { get; set; }
        public string ProviderCode { get; set; } = string.Empty;
        public string availToken { get; set; } = string.Empty;
        public string RequestCode { get; set; } = string.Empty;
        public string? ExtraBedDescription { get; set; }
        public string? BreakfastDescription { get; set; }
        public string? ChannelName { get; set; }
        public bool OnRequest { get; set; }
        public string? Currency { get; set; }
        [JsonExtensionData]
        public Dictionary<string, JsonElement>? AdditionalFields { get; set; }
    }
}
