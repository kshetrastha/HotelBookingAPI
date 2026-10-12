using HotelBooking_Client.Enum;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelBooking_Client.Models.Cregis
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
        public string Currency { get; set; } = string.Empty;
        public string BookingOrderId { get; set; } = string.Empty;
    }
    public class CregisAddressRequest
    {
        public string ClientId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string ChainType { get; set; } = string.Empty;
       public string BookingRef { get; set; } = string.Empty;
        public string Currency { get; set; } = "SGD";
        public CregisBookingSource BookingSource { get; set; } = CregisBookingSource.TpHotel;
    }
}