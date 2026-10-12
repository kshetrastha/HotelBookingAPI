using System.ComponentModel;

namespace hotelBooking.Shared.Enumerations.DynamicPages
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
