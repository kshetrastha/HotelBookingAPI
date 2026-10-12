using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace hotelBooking.Shared.Enumerations.GlobalSettingEnumeration
{

    public enum SenangAccountType
    {
        Saving = 1,
        Current
    }

    // Display Description is used as default value to seed
    public enum GlobalSettingEnum
    {
        [Display(Name = "Default Hotel Comission", Description = "0.90")]
        [Description("(eg: 0.90 for 90%)")]
        DefaultCommission = 1,
        [Display(Name = "Loyalty Point", Description = "1")]
        [Description("(eg: 1 for 1 loyalty point)")]
        LoyaltyPoint,
        [Display(Name = "Loyalty Allocation Percentage", Description = "0.05")]
        [Description("(eg: 0.05 for 5%)")]
        LoyaltyAllocation,
        [Display(Name = "Admin Email", Description = "atcops12@gmail.com")]
        [Description("(All emails are sent here)")]
        AdminEmail,
        [Display(Name = "Alternate Email", Description = "reservationsanggunkl@gmail.com")]
        [Description("(Other email to send)")]
        AlternateEmail,
    }
}
