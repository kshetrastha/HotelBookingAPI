namespace hotelBooking.Domain.Entities.Region.DataTransferObjects
{
    public class Datum
    {
        public string iso2 { get; set; }
        public string iso3 { get; set; }
        public string country { get; set; }
        public List<string> cities { get; set; }
    }

    public class CountriesApiModel
    {
        public bool error { get; set; }
        public string msg { get; set; }
        public List<Datum> data { get; set; }
    }

}
