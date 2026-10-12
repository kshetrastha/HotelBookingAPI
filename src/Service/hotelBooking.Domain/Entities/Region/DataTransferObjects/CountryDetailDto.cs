namespace hotelBooking.Domain.Entities.Region.DataTransferObjects
{
    public class CountryDetailDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Alpha2Code { get; set; }
        public string Alpha3Code { get; set; }
        public string DialCode { get; set; }
        public string Currency { get; set; }
    }
}
