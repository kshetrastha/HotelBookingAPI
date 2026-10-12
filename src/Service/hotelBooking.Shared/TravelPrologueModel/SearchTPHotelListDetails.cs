namespace hotelBooking.Shared.TravelPrologueModel
{
    public class SearchTPHotelListDetailsRequest
    {
        public string[] TPHotelIds { get; set; }
        public string CheckIn { get; set; }
        public string CheckOut { get; set; }
        public string RoomFormat { get; set; }
        public string Nationality { get; set; }
        public string Token { get; set; }
    }


    #region Hotel details response

    public class SearchTpHotelListDetailsResponse
    {
        public TP_Hotel[] Hotels { get; set; }
        public bool IsSuccess { get; set; }
        public object Error { get; set; }
        public bool IsExhausted { get; set; }
        public string? RequestId { get; set; }
        public int Total { get; set; }
    }

    public class TP_Hotel
    {
        public string TPHotelID { get; set; }
        public string HotelName { get; set; }
        public bool HasFreeInternet { get; set; }
        public string[] Promotions { get; set; }
        public float TotalCostInclusive { get; set; }
        public string Currency { get; set; }
        public DateTime FreeCancellationDateTime { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string RoomId { get; set; }
        public string RoomName { get; set; }
        public bool IsBreakfastIncluded { get; set; }
        public TPHotelImage[] Images { get; set; }
        public float StarRating { get; set; }
    }

    public class TPHotelImage
    {
        public object Title { get; set; }
        public string URL { get; set; }
    }

    #endregion

}
