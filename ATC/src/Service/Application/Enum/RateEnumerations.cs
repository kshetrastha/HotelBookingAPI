using System.ComponentModel;

namespace Application.Enum
{
    public enum Days
    {
        [Description("Sunday")]
        Sunday = 1,
        [Description("Monday")]
        Monday,
        [Description("Tuesday")]
        Tuesday,
        [Description("Wednesday")]
        Wednesday,
        [Description("Thursday")]
        Thursday,
        [Description("Friday")]
        Friday,
        [Description("Saturday")]
        Saturday,
    }

    public enum AllotmentTypeEnum
    {
        Normal = 1,
        Committed
    }   

    public enum AccommodationType
    {
        Pax = 1,
        Room
    }

    public enum AccommodationPeriodType
    {
        Night = 1,
        Stay
    }
}
