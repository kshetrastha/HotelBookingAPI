namespace hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
public class TransferZoneCreateModel
{
    public string Name { get; set; }
    public DateTimeOffset? TimeOffset { get; set; }
    public int CityId { get; set; }

    public List<Guid>? Places { get; set; }
}
