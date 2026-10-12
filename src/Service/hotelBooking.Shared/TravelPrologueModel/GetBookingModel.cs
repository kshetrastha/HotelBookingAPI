namespace hotelBooking.Shared.TravelPrologueModel
{
    public class GetBookingModel
    {
        public string Token { get; set; } = string.Empty;
        public string BookingRef { get; set; } = string.Empty;
        public string? AgentBookingRef { get; set; }
    }


    public class BookingDetailsResponse
    {
        public Booking Booking { get; set; }
        public bool IsSuccess { get; set; }
        public string? Error { get; set; }
    }

    public class Booking
    {
        public string BookingRef { get; set; }
        public string? AgentBookingRef { get; set; }
        public string BookingStatus { get; set; }
        public DateTime BookingDate { get; set; }
        public DateTime? CancelledDate { get; set; }
        public List<Product> Products { get; set; }
    }

    public class Product
    {
        public string ProductName { get; set; }
        public string ProductCity { get; set; }
        public string ProductCountry { get; set; }
        public DateOnly CheckIn { get; set; }
        public DateOnly CheckOut { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public string CancellationPolicy { get; set; }
        public string ProviderConfirmationCode { get; set; }
        public string? SupplierConfirmationCode { get; set; }
        public string? SupplierConfirmationRemarks { get; set; }
        public string? Remarks { get; set; }
        public HotelInfo Hotel { get; set; }
        public List<BookingTraveller> Travellers { get; set; }
    }

    public class HotelInfo
    {
        public int Adult { get; set; }
        public int Child { get; set; }
        public int RoomTotal { get; set; }
        public List<HotelRoom> HotelRooms { get; set; }
    }

    public class HotelRoom
    {
        public int RoomNumber { get; set; }
        public string RoomDescription { get; set; }
        public bool IncludeBreakfast { get; set; }
        public string ImportantInformation { get; set; }
    }

    public class BookingTraveller
    {
        public int SequenceNo { get; set; }
        public string TravellerType { get; set; }
        public string Salutation { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public int RoomPreference { get; set; }
    }
}
