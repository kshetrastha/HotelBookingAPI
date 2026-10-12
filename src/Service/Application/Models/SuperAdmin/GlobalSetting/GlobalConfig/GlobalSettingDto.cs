using Application.Enum;

namespace Application.Models.SuperAdmin.GlobalSetting.GlobalConfig
{
    public class GlobalSettingDto
    {
        public Guid Id { get; set; }
        public string Value { get; set; }
        public GlobalSettingEnum SettingType { get; set; }
    }
}
