namespace hotelBooking.Domain.Entities.Package.DataTransferObjects;
public class StaticPackageCreateModel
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
    public int CountryId { get; set; }
    public string CountryName { get; set; } = string.Empty;
    public List<DestinationCreateUpdateModel> Destination { get; set; }
}

public class DestinationCreateUpdateModel
{
    public Guid Id { get; set; }
    public Guid StaticDetailId { get; set; }
    public int CityId { get; set; }
    public string CityName { get; set; } = string.Empty;
}
