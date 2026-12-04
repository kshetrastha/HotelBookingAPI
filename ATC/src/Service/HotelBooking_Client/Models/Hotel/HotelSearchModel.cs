using HotelBooking_Client.Constant;

namespace HotelBooking_Client.Models.Hotel
{
    public class HotelSearchModel 
    {
        // message from the API when the search was rejected (e.g. check-in more than a year ahead)
        public string? SearchMessage { get; set; }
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
        public int Room { get; set; }
        public int Adult { get; set; }
        public int Child { get; set; }
        public List<SearchPAXModel> PAX { get; set; }

        public int? CityId { get; set; }
        public string? City { get; set; }
        public string SearchKey { get; set; }
        public string? Origin { get; set; }
        public bool IsAddToHistory { get; set; } = false;
        public int PageNum { get; set; }
        public int TotalRow { get; set; }
        public int SortingId { get; set; }
        public string OrderBy
        {
            get
            {
                return HotelSearchConstants.GetColumnName(SortingId);
            }
        }
        public bool IsAsc
        {
            get
            {
                return HotelSearchConstants.GetOrder(SortingId);
            }
        }
        public List<SearchDetailDto> DataList { get; set; }

        public List<ExternalHotelSurcharge> ExternalSurcharges { get; set; }

        public bool ATCExhausted { get; set; }
        public bool ChariotExhausted { get; set; }
        public bool TravelPrologueExhausted { get; set; }
        public int ATCCount { get; set; }
        public int ChariotCount { get; set; }
        public int TravelAffiliateCount { get; set; }
        public string? RequestId { get; set; }
    }

    public class SearchPAXModel
    {
        public int RoomNumber { get; set; }
        public int Adult { get; set; } = 2;
        public int Child { get; set; } = 0;
        public List<ChildAgeModel> ChildAges { get; set; } = new();
    }
    public class ChildAgeModel
    {
        public int ChildIndex { get; set; }
        public int ChildAge { get; set;  }
        public int RoomNumber { get; set;  }
    }
}
