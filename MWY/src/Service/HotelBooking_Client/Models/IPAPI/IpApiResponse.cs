namespace HotelBooking_Client.Models.IPAPI
{
    public class IpApiResponse
    {
        public string Status { get; set; }       // "success" or "fail"
        public string Country { get; set; }      // "United States"
        public string CountryCode { get; set; }  // "US"
        public string RegionName { get; set; }   // "California"
        public string City { get; set; }         // "Los Angeles"
        public string Timezone { get; set; }     // "America/Los_Angeles"
        public string Isp { get; set; }
        public string Query { get; set; }        // the IP address queried
    }
}
