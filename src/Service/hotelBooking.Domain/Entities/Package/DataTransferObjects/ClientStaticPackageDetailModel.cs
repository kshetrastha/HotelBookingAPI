namespace hotelBooking.Domain.Entities.Package.DataTransferObjects;
public class ClientStaticPackageDetailModel : FeaturedPackageDto
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime SaleStartDate { get; set; }
    public DateTime SaleEndDate { get; set; }
    public DateTime TravelStart { get; set; }
    public DateTime TravelEnd { get; set; }
    public int MinAdt { get; set; }
    public int MaxAdt { get; set; }
    public int MinChld { get; set; }
    public int MaxChld { get; set; }
    public string OperationDays { get; set; }
    public string Highlight { get; set; }
    public string ImportantNote { get; set; }
    public string TermsAndCondition { get; set; }
    public string Inclusion { get; set; }
    public string Exclustion { get; set; }
    public ClientPackageItineraryDto PackageItinerary { get; set; }
    public List<ClientDayToDayItineraryDto> DayToDyItinerary { get; set; }
    public List<ClientStaticPriceDto> PriceList { get; set; }
    public List<PackageHotelDetail> HotelList { get; set; }
}

public class PackageHotelDetail
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string CountryName { get; set; } = default!;
    public string CityName { get; set; } = default!;
    public string? Description { get; set; }
    public int Star { get; set; }
    public string FileURL { get; set; } = default!;
}

public class ClientPackageItineraryDto
{
    public string? Description { get; set; }
    public string? FileURL { get; set; }
}
public class ClientDayToDayItineraryDto
{
    public int Days { get; set; }
    public string Info { get; set; }
    public bool HasLunch { get; set; }
    public bool HasBreakfast { get; set; }
    public bool HasDinner { get; set; }
    public string? FileURL { get; set; }
}

public class ClientStaticPriceDto
{
    public int Order { get; set; }
    public string Type { get; set; }
    public decimal? Cost { get; set; }
    public decimal? Markup { get; set; }
    public bool IsMarkupPercentage { get; set; }
    public decimal? Selling { get; set; }
}