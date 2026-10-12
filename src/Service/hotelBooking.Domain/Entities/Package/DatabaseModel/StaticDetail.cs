using hotelBooking.Domain.Entities.Region.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Package.DatabaseModel;

[Table("StaticDetail", Schema = "Package")]
public class StaticDetail : EntityBase
{
    public string Name { get; set; }
    public string Code { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime SaleStartDate { get; set; }
    public DateTime SaleEndDate { get; set; }
    public DateTime TravelStart { get; set; }
    public DateTime TravelEnd { get; set; }
    public int Days { get; set; }
    public int Night { get; set; }
    public int MinAdt { get; set; }
    public int MaxAdt { get; set; }
    public int MinChld { get; set; }
    public int MaxChld { get; set; }
    public string OperationDays { get; set; }
    public string Highlight { get; set; }
    public string Description { get; set; }
    public string ImportantNote { get; set; }
    public string TermsAndCondition { get; set; }
    public string Inclusion { get; set; }
    public string Exclustion { get; set; }
    public virtual ICollection<PackageDestination> Destination { get; set; }
    public virtual ICollection<StaticPackagePrice> PriceList { get; set; } = new List<StaticPackagePrice>();
    public virtual ICollection<DayToDayItinerary> ItineraryList { get; set; } = new List<DayToDayItinerary>();
    public virtual ICollection<PackageHotel> PackageHotel { get; set; } = new List<PackageHotel>();
    public virtual PackageItinerary PackageItinerary { get; set; } = new PackageItinerary();

    [ForeignKey("CountryId")]
    public Country Country { get; set; }
    public int CountryId { get; set; }
}
