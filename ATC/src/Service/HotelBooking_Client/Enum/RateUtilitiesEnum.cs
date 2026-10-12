using System.ComponentModel.DataAnnotations;

namespace HotelBooking_Client.Enum
{
    public enum CancellationNoticeType
    {
        Day = 1,
        Hours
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
}
