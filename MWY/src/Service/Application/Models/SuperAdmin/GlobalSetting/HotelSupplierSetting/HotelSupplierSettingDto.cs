namespace Application.Models.SuperAdmin.GlobalSetting.HotelSupplierSetting
{
    public class HotelSupplierSettingsModel
    {
        public List<HotelSupplierSettingDto> DataList { get; set; } = new();
    }
    public class HotelSupplierSettingDto
    {
        public Guid Id { get; set; }
        public string SupplierName { get; set; }
        public string ApiEndpoint { get; set; }
        public string ApiKey { get; set; }
        public int PrecedenceOrder { get; set; }
        public bool IsActive { get; set; }
    }
}
