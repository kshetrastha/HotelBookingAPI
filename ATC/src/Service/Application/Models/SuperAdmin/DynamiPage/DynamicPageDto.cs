using Application.Enum;

namespace Application.Models.SuperAdmin.DynamiPage
{
    public class DynamicPageDto
    {
        public Guid Id { get; set; }
        public DynamicPage SettingType { get; set; }
        public string SettingTypeDescription { get; set; }
        public string Description { get; set; }
    }
}
