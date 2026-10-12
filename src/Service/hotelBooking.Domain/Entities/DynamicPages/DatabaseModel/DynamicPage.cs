using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.DynamicPages.DatabaseModel
{
    [Table("Page", Schema = "Dynamic")]
    public class DynamicPage : EntityBase
    {
        public Shared.Enumerations.DynamicPages.DynamicPage SettingType { get; set; }
        public string SettingTypeDescription { get; set; }
        public string Description { get; set; }
    }
}
