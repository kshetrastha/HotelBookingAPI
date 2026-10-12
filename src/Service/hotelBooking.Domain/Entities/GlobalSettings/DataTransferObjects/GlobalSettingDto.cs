using hotelBooking.Shared.Enumerations.GlobalSettingEnumeration;

namespace hotelBooking.Domain.Entities.GlobalSettings.DataTransferObjects
{
    public class GlobalSettingDto
    {
        public Guid Id { get; set; }
        public string Value { get; set; }
        public GlobalSettingEnum SettingType { get; set; }
    }
}
