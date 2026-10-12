namespace hotelBooking.Domain.Entities.Package.DataTransferObjects;
public class DayToDayItineraryCreateUpdateModel
{
    public Guid Id { get; set; }
    public Guid StaticDetailId { get; set; }
    public int Days { get; set; }
    public string Info { get; set; }
    public bool HasLunch { get; set; }
    public bool HasBreakfast { get; set; }
    public bool HasDinner { get; set; }

    public string? FileURL { get; set; }
    public Guid? FileDetailId { get; set; }
}
