using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace hotelBooking.Shared.settings
{
    public class HotelSupplierSettingDto
    {
        public Guid Id { get; set; }
        public string SupplierName { get; set; }
        public string ApiEndpoint { get; set; }
        public string ApiKey { get; set; }
        public int PrecedenceOrder { get; set; }
        public bool IsActive { get; set; }
        public List<InternalHotelDto> InternalHotels { get; set; }

    }
    public class InternalHotelDto
    {
        public Guid Id { get; set; }

        public string? HotelName { get; set; }
        public string TpHotelId { get; set; } = null!;
        public Guid HotelSupplierSettingsId { get; set; }
        public string? HotelBedId { get; set; }
    }
}
