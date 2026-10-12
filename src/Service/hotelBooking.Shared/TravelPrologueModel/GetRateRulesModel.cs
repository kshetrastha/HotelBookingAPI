using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Shared.TravelPrologueModel
{
    public class GetRateRulesModel
    {
        public string RequestCode { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public string SubToken { get; set; } = string.Empty;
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
        public decimal? DisplayAmount { get; set; }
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


}
