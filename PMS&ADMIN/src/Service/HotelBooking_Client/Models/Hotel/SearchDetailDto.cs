namespace HotelBooking_Client.Models.Hotel
{
    public class SearchDetailDto
    {
        public Guid HotelDetailsId { get; set; }
        public double Amount { get; set; }
        public string Name { get; set; } = default!;
        public string CountryName { get; set; } = default!;
        public string CityName { get; set; } = default!;
        public string? Description { get; set; }
        public string? ImportantNotes { get; set; }
        public int Star { get; set; }
        public string FileURL { get; set; } = default!;
        public string ContentType { get; set; } = default!;
        public List<FacilitiesSearchModel> Facilities { get; set; }
        public string? TpHotelId { get; set; }
        public bool ThirdParty { get; set; } = false;
        public string Currency { get; set; }
        public bool IsChariot { get; set; }
        // Travel Affiliate: Amount is the stored "starting from" price; live rates come from the detail page
        public bool IsIndicativePrice { get; set; }
        public bool PriceAvailable { get; set; } = true;

    }
}
