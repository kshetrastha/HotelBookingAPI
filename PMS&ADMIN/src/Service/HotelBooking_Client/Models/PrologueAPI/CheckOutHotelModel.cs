using HotelBooking_Client.Models.Hotel;
using System.Security.Policy;

namespace HotelBooking_Client.Models.PrologueAPI
{
    public class CheckOutHotelModel
    {
        public string Currency { get; set; } = string.Empty;
        public decimal Surcharge { get; set; }
        public ContactPersonDetailDto ContactPerson { get; set; } = new();
        public List<TpPaxDetails> PAXDetail { get; set; } = new();
        public void InitializeDate()
        {
            if (string.IsNullOrWhiteSpace(DateRange))
            {
                var today = DateOnly.FromDateTime(DateTime.Today);
                var tomorrow = today.AddDays(1);
                DateRange = $"{today:yyyy/MM/dd}-{tomorrow:yyyy/MM/dd}";
            }
        }
        public DateOnly CheckInDate
        {
            get
            {
                InitializeDate();
                return DateOnly.Parse(DateRange.Split('-')[0].Trim());
            }
        }
        public DateOnly CheckOutDate
        {
            get
            {
                InitializeDate();
                return DateOnly.Parse(DateRange.Split('-')[1].Trim());
            }
        }
        public string Address { get; set; }
        public List<SearchPAXModel> PAX { get; set; } = new();
        public List<TpRoomLists> roomList { get; set; } = [];
        public string Nationality { get; set; } = default!;
        public string DateRange { get; set; }
        public int Room { get; set; }
        public int Adult { get; set; }
        public int Child { get; set; }
       
        public HotelDetailSearchDto HotelDetail { get; set; } = new();
        public string PaymentType { get; set; }
        public decimal TotalAmount { get; set; }
        public string UserId { get; set; } = string.Empty;

        public string RoomInfo { get; set; }
        public List<ExternalHotelSurcharge> ExternalSurcharges { get; set; } = new();


    }

    public class TpRoomLists
    {
        public string HotelId { get; set; } = string.Empty;
        public string RequestCode { get; set; } = string.Empty;
        public string AvailToken { get; set; } = string.Empty;
        public string ProviderCode { get; set; } = string.Empty;
        public string roomDescription { get; set; } = string.Empty;
        public decimal roomTotalCoastInclusive { get; set; } 
        public int numberOfRooms { get; set; }
        public decimal PriceSelected { get; set; }
        public string RoomTypeCode { get; set; } = string.Empty;
        public string RoomCategoryCode { get; set; } = string.Empty;
        public string RoomCode { get; set; } = string.Empty;
        public List<RateRulesResponseModel> RoomRates { get; set; } = new();
        public string SelectedRoomRates { get; set; } = string.Empty;
    }


    public class RateRulesResponseModel
    {
        public string HotelName { get; set; }
        public string? HotelImage { get; set; }
        public string? StarRating { get; set; }
        public string? Chaincode { get; set; }
        public string HotelId { get; set; }
        public string TpHotelId { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? Postalcode { get; set; }
        public string? bf_type { get; set; }
        public List<PriceBreakDown> PriceBreakDown { get; set; }
        public string? purchaseToken { get; set; }
        public string? agencyReference { get; set; }
        public bool IsOwnProduct { get; set; }
        public double totalCostPayable { get; set; }
        public double ActualTotalCostInclusive { get; set; }
        public double OtherTotalCostPayable { get; set; }
        public double CreditExchangerate { get; set; }
        public double DisplayExchangerate { get; set; }
        public bool RequireOneNamePerRoom { get; set; }
        public string? ChannelName { get; set; }
        public string? availtoken { get; set; }
    }

    public class PriceBreakDown
    {
        public string? key { get; set; }
        public string HotelId { get; set; }
        public string TpHotelId { get; set; }
        public string RoomDescription { get; set; }
        public string? RoomTypeCode { get; set; }
        public string? RoomCategoryCode { get; set; }
        public string? RoomType { get; set; }
        public string? RoomCategory { get; set; }
        public string? RatePlanCode { get; set; }
        public string? RoomCode { get; set; }
        public string RateCode { get; set; }
        public string RateAccessCode { get; set; }
        public double TotalCost { get; set; }
        public double OtherTotalCost { get; set; }
        public string? TotalCostCurrecy { get; set; }
        public double Taxes { get; set; }
        public string? TaxesCurrency { get; set; }
        public double TaxesAndFees { get; set; }
        public string? TaxesAndFeesCurrency { get; set; }
        public double DistributorFee { get; set; }
        public string? DistributorFeeCurrency { get; set; }
        public double CheckoutFee { get; set; }
        public string? CheckoutFeeCurrency { get; set; }
        public List<DailyRate>? DailyTotalCostInclusive { get; set; }
        public double TotalCostInclusive { get; set; }
        public string TotalCostInclusiveCurrency { get; set; }
        public List<DailyRate>? DailyRates { get; set; }
        public double TotalStrikeRate { get; set; }
        public string? TotalStrikeRateCurrency { get; set; }
        public List<string>? ListHotelFees { get; set; }
        public List<Promotion>? Listpromotions { get; set; }
        public CancellationPolicy? CancellationPolicy { get; set; }
        public List<CancellationPolicies>? CancellationPolicies { get; set; }
        public string? bed_type { get; set; }
        public bool? isbreakfast { get; set; }
        public string? bf_type { get; set; }
        public string commentContract { get; set; }
        public string? adultIDs { get; set; }
        public string? childIDs { get; set; }
        public int? isBreakfastIncluded { get; set; }
        public int? breakfastIncludedForNoOfAdults { get; set; }
        public int? breakfastIncludedForNoOfChildren { get; set; }
        public double? BreakfastChargesPerExtraAdult { get; set; }
        public double? BreakfastTotalCost { get; set; }
        public string? mealPlan { get; set; }
        public int? isExtraBedsRequired { get; set; }
        public int? ExtraBedsRequiredForAdults { get; set; }
        public int? ExtraBedsRequiredForChildren { get; set; }
        public double? ActualTotalCostInclusive { get; set; }
        public string? ActualTotalCostInclusiveCurrency { get; set; }
        public double? Exchangerate { get; set; }
        public string? ExtraBedDescription { get; set; }
        public string? BreakfastDescription { get; set; }
        public bool OnRequest { get; set; }
        public decimal DisplayAmount { get; set; } = 0.0M;
        public string? Currency { get; set; }
    }

    public class DailyRate
    {
        public string Date { get; set; }
        public double TotalCostInclusive { get; set; }
    }

    public class Promotion
    {
        public string? code { get; set; }
        public string? amount { get; set; }
        public string? endDate { get; set; }
        public string? startDate { get; set; }
        public string shortMarketingText { get; set; }
        public string? nightsRequired { get; set; }
        public string? nightsFree { get; set; }
        public bool? isPosExclusive { get; set; }
    }

    public class CancellationPolicy
    {
        public string Description { get; set; }
        public string? OrbitzPenalty { get; set; }
        public string? HotelPenalty { get; set; }
        public string PenaltyTypeCode { get; set; }
        public string PenaltyType { get; set; }
        public string AsOfDate { get; set; }
    }

    public class CancellationPolicies
    {
        public string CancelBefore { get; set; }
        public string CancelType { get; set; }
        public string CancelAmountType { get; set; }
        public string? CancelNoOfNight { get; set; }
        public string CancelValue { get; set; }
        public string? CancelAmount { get; set; }
        public string CancelCurrency { get; set; }
    }

    public class TpPaxDetails
    {
        public int Index { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string CountryCode { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string TravellerType { get; set; } = string.Empty;
        public string Salutation { get; set; } = string.Empty;
        public string Nationality { get; set; } = string.Empty;
        public string InRoomNo { get; set; } = string.Empty;
    }
}

