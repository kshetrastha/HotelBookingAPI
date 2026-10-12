using System.ComponentModel;

namespace HotelBooking_Client.Enum
{
    public enum DynamicPage
    {
        [Description("Terms and Condition")]
        TermsAndCondition = 1,
        [Description("Privacy policy")]
        PrivacyPolicy,
        [Description("Shipping, Cancellation and Refund Policy")]
        ShippingAndCancellation
    }
}
