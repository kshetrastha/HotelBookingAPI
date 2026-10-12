using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Shared.CregisModels
{
    public class CregisAddressResponse
    {
        public string Code { get; set; }
        public string Msg { get; set; }
        public CregisAddressData Data { get; set; }
    }
    public class CregisAddressData
    {
        public string Address { get; set; }

        public decimal? RequestedAmount { get; set; }
        [Column(TypeName = "decimal(18,8)")]
        public decimal? TokenRate { get; set; }
    }
}
