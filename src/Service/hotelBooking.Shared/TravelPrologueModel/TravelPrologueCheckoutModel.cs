using System.Text.Json.Serialization;

namespace hotelBooking.Shared.TravelPrologueModel
{

    public class TravelPrologueCheckoutModel
    {
        public ContactPersonDetailDto ContactPerson { get; set; } = new();
        public List<TpPaxDetails> PAXDetail { get; set; } = new();       
        public List<TpRoomLists> roomList { get; set; } = new();
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public string RoomInfo { get; set; } = string.Empty;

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
    }





    public class TpPaxDetails
    {
        public int Index { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string CountryCode { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string TravellerType { get; set; } = string.Empty;
        public string Salutation { get; set; } = string.Empty;
        public string Nationality { get; set; } = string.Empty;
        public string InRoomNo { get; set; } = string.Empty;
    }

    public class ContactPersonDetailDto
    {
        public Guid? UserId { get; set; }
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public string AddressLine1 { get; set; } = default!;
        public string? AddressLine2 { get; set; } = default!;
        public string State { get; set; } = default!;
        public string ZipCode { get; set; } = default!;
        public string Country { get; set; } = default!;
        public string City { get; set; } = default!;
        public string? SpecialRequests { get; set; } = default!;
    }
}
