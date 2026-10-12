using hotelBooking.Shared.Enumerations.GlobalSettingEnumeration;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.GlobalSettings.DatabaseModel
{
    [Table("Global", Schema = "Setting")]
    public class GlobalSetting : EntityBase
    {
        public GlobalSettingEnum SettingType { get; set; }
        public string Value { get; set; }
    }
}
