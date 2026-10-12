namespace HotelBooking_Client.Models.Package;

public class BasicPackageSearchModel
{
    public int? Nationality { get; set; }
    public DateOnly CheckInDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    public int Room { get; set; } = 1;
    public int Adult { get; set; } = 1;
    public int Child { get; set; } = 0;
}
