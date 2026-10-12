namespace hotelBooking.Domain.Common.Client
{
    public class BasicHotelSearchModel : BasicSearchModel
    {
        public int? Nationality { get; set; }
        public DateOnly CheckOutDate { get; set; }
        public int Room { get; set; }
    }

    public class BasicSearchModel
    {
        public DateOnly CheckInDate { get; set; }
        public int Adult { get; set; }
        public int Child { get; set; }
    }
}
