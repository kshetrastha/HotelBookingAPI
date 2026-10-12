using HotelBooking_Client.Constant;
using HotelBooking_Client.Models.Hotel;

namespace HotelBooking_Client.Models.PrologueAPI
{
    public class PTHotelSearchModel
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

        public string Country { get; set; }
        public int City { get; set; }
        public string CityName { get; set; }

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
        public List<TP_Hotel> DataList { get; set; }



    }

    #region Hotel details response

    public class SearchTpHotelListDetailsResponse
    {
        public TP_Hotel[] Hotels { get; set; }
        public bool IsSuccess { get; set; }
        public object Error { get; set; }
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


    #region Hotel details

    public class TPHotelDetailModel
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
        public string HotelId { get; set; }
        public int CityId { get; set; }
        public int Room { get; set; }
        public int Adult { get; set; }
        public int Child { get; set; }
        public List<SearchPAXModel> PAX { get; set; }

    }


    #endregion

}
