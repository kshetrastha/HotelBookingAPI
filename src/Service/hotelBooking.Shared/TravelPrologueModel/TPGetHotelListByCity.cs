using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Shared.TravelPrologueModel
{
    public class TPGetHotelListByCityRequest
    {
        public string Token { get; set; } = string.Empty;
        public int CityId { get; set; } 
    }

    public class TPGetHotelListByCityResponse
    {
        public PrologueHotel[] Hotels { get; set; }
        public bool IsSuccess { get; set; }
        public object Error { get; set; }
    }

    public class PrologueHotel
    {
        public string TpHotelId { get; set; }
        public string HotelName { get; set; }
    }

}
