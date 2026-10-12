using HotelBooking_Client.Models.Common;

namespace HotelBooking_Client.Models.Package;

public class StaticPackageDetailModel : StaticPackageDetailSearchModel
{
    public new Guid Id { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }
    public int Days { get; set; }
    public int Night { get; set; }
    public string Description { get; set; }
    public int CountryId { get; set; }
    public string CountryName { get; set; }
    public string Destination { get; set; }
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
    public PackageItineraryDto PackageItinerary { get; set; }
    public List<DayToDayItineraryDto> DayToDyItinerary { get; set; }
    public List<StaticPriceDto> PriceList { get; set; }
    public List<FileDetailModel> Images { get; set; }
    public List<FeaturedPackageDto> RecommendationList { get; set; } = new();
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
public class PackageItineraryDto
{
    public string? Description { get; set; }
    public string? FileURL { get; set; }
}
public class DayToDayItineraryDto
{
    public int Days { get; set; }
    public string Info { get; set; }
    public string FileURL { get; set; }
    public bool HasLunch { get; set; }
    public bool HasBreakfast { get; set; }
    public bool HasDinner { get; set; }
    public string SubText
    {
        get
        {
            string str = $"{(HasBreakfast ? "Breakfast Included," : "")}{(HasLunch ? " Lunch Included," : "")}{(HasDinner ? " Dinner Included" : "")}";
            return str.TrimEnd(',');
        }
    }
}

public class StaticPriceDto
{
    public string Type { get; set; }
    public decimal? Cost { get; set; }
    public decimal? Markup { get; set; }
    public bool IsMarkupPercentage { get; set; }
    public decimal? Selling { get; set; }
}