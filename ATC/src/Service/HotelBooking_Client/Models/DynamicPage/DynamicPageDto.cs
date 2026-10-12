namespace HotelBooking_Client.Models.DynamicPage
{
    public class DynamicPageDto
    {
        public Guid Id { get; set; }
        public Enum.DynamicPage SettingType { get; set; }
        public string SettingTypeDescription { get; set; }
        public string Description { get; set; }
    }
}
