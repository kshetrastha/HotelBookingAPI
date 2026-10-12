using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Application.Enum
{
    enum DetailSidebar
    {
        Master = 1,
        Room,
        Rate,
        Photos,
        CountryGroup,
        SelfBooking
    }

    enum HotelMasterTopBar
    {
        Detail = 1,
        Address,
        Facilities,
        Amenities,
        Contact,
        RoomType,
        PopularLandmark,
        Configuration,
        Payment
    }

    enum RatePlanType
    {
        Rate = 1,
        Allotment,
        Cancellation,
        CancellationPopUp,
        CancellationOverride,
        RateAllotmentSummary,
        SurCharge,
        SurChargePopup,
        MarketRestriction,
        HotelRestriction,
        HotelRestrictionPopUp
    }
    public enum CancellationPenalityType
    {
        [Display(Name = "Fullduration Penalty")]
        FulldurationPenalty = 1,
        [Display(Name = "Night Penalty")]
        NightPenalty,
        [Display(Name = "Amount Penalty")]
        AmountPenalty
    }
    public enum CancellationNoticeType
    {
        Day = 1,
        Hours
    }
    enum HotelRoomTopBar
    {
        Configuration,
        Inventory
    }
    public enum ChargeFor
    {
        Adult = 1,
        Child
    }
    public enum LandmarkEnum
    {
        [Description("Popular landmark")]
        PopularLandmark = 1,
        [Description("What's nearby")]
        Nearby,
        [Description("Closest Airport")]
        ClosestAirport,
        [Description("Restaurants and cafes")]
        Restaurants,
        [Description("Top Attraction")]
        TopAttraction,
        [Description("Public Transportation")]
        PublicTransportation,
        [Description("Hospital or Clinic")]
        HospitalClinic,
        [Description("Convenience store")]
        Convenience,
        [Description("Shopping ")]
        Shopping
    }
}
