namespace HotelBooking_Client.Models.Common;

public class DropdownModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}
public class RegionDropdownModel
{
    public int Id { get; set; }

    /// <summary>
    /// Name of country or city for dropdown
    /// </summary>
    public string Text { get; set; }
    public string Alpha2Code { get; set; }

}
