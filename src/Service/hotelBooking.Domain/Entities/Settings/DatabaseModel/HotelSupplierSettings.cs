using hotelBooking.Domain.Entities.TravelPrologue;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Domain.Entities.Settings.DatabaseModel
{
    [Table("HotelSupplierSettings", Schema = "Setting")]
    public class HotelSupplierSettings : EntityBase
    {
        public string SupplierName { get; set; }
        public string ApiEndpoint { get; set; }
        public string ApiKey { get; set; }
        public int PrecedenceOrder { get; set; }
        public virtual ICollection<InternalHotels> InternalHotels { get; set; }
    }
}
