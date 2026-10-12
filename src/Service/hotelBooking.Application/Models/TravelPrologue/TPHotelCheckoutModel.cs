using hotelBooking.Application.Features.TravelPrologue.Queries.GetHotelList;
using hotelBooking.Domain.Entities.ExternalHotelSurcharges.DatabaseModel;
using hotelBooking.Shared.TravelPrologueModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Models.TravelPrologue
{
    public class TPHotelCheckoutModel
    {
        public string Address { get; set; }

        public List<SearchPAXModel> PAX { get; set; } = new();
        public List<TpRoomLists> roomList { get; set; } = [];
        public string Nationality { get; set; } = string.Empty;
        public string DateRange { get; set; } = string.Empty;
        public int Room { get; set; }
        public int Adult { get; set; }
        public int Child { get; set; }

        public List<ExternalHotelSurcharge> ExternalSurcharges { get; set; } = new();

    }

    public class TpRoomLists
    {
        public string HotelId { get; set; } = string.Empty;
        public string RequestCode { get; set; } = string.Empty;
        public string AvailToken { get; set; } = string.Empty;
        public string ProviderCode { get; set; } = string.Empty;
        public string roomDescription { get; set; } = string.Empty;
        public decimal roomTotalCoastInclusive { get; set; }
        public int numberOfRooms { get; set; }
        public decimal PriceSelected { get; set; }
        public string RoomTypeCode { get; set; } = string.Empty;
        public string RoomCategoryCode { get; set; } = string.Empty;
        public string RoomCode { get; set; } = string.Empty;
        public List<RateRulesResponseModel> RoomRates { get; set; } = new();

    }
}
