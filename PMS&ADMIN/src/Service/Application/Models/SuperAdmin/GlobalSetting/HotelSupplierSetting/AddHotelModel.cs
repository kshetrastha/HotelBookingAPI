using System.ComponentModel.DataAnnotations.Schema;

namespace Application.Models.SuperAdmin.GlobalSetting.HotelSupplierSetting
{
    public class InternalHotelListModel
    {
        public Guid HotelSupplierSettingsId { get; set; }
        public string SupplierName { get; set; }
        public List<InternalHotelDto> InternalHotels { get; set; } = new List<InternalHotelDto>();
        public IFormFile? HotelFile { get; set; }
    }
    public class InternalHotelDto
    {
        public string? HotelName { get; set; }
        public string TpHotelId { get; set; } = null!;
        public string? HotelBedId { get; set; }
    }

    public class InternalHotelModel
    {
        public Guid Id { get; set; }
        public string? HotelName { get; set; }
        public string TpHotelId { get; set; } = null!;

        public Guid HotelSupplierSettingsId { get; set; }
        public string? HotelBedId { get; set; }
        public bool IsActive { get; set; }
    }
    public class ToggleStatusModel
    {
        public Guid Id { get; set;  }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
    }
}
