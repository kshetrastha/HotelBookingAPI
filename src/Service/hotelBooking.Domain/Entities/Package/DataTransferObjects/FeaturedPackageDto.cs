namespace hotelBooking.Domain.Entities.Package.DataTransferObjects;
public class FeaturedPackageDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }
    public int Days { get; set; }
    public int Night { get; set; }
    public string Description { get; set; }
    public int CountryId { get; set; }
    public string CountryName { get; set; }
    public string Destination { get; set; }
    public decimal StartingPrice { get; set; }
    public string? FileURL { get; set; }
}
