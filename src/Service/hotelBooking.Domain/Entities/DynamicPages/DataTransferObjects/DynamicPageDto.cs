namespace hotelBooking.Domain.Entities.DynamicPages.DataTransferObjects
{
    public class DynamicPageDto
    {
        public Guid Id { get; set; }
        public Shared.Enumerations.DynamicPages.DynamicPage SettingType { get; set; }
        public string SettingTypeDescription { get; set; }
        public string Description { get; set; }
    }
}
