namespace HotelBooking_Client.Models.Hotel
{
    public class HotelDetailSearchModel
    {
        public void InitializeDate()
        {
            if (string.IsNullOrWhiteSpace(DateRange))
            {
                var today = DateOnly.FromDateTime(DateTime.Today);
                var tomorrow = today.AddDays(1);
                DateRange = $"{today:yyyy/MM/dd}-{tomorrow:yyyy/MM/dd}";
            }
        }
        public int? Nationality { get; set; }
        public string DateRange { get; set; }
        public DateOnly CheckInDate
        {
            get
            {
                InitializeDate();
                return DateOnly.Parse(DateRange.Split('-')[0].Trim());
            }
        }
        public DateOnly CheckOutDate
        {
            get
            {
                InitializeDate();
                return DateOnly.Parse(DateRange.Split('-')[1].Trim());
            }
        }
        public int Room { get; set; } = 1;
        public int Adult { get; set; } = 2;
        public int Child { get; set; } = 0;
        public List<SearchPAXModel> PAX { get; set; } = new();



        public string SearchKey { get; set; }
        public Guid HotelId { get; set; }
        public bool IsAddToHistory { get; set; } = false;

        public string TpHotelId { get; set; } = string.Empty;
        public bool ThirdParty { get; set; }
        public string Source { get; set; } = string.Empty;

    }
}
