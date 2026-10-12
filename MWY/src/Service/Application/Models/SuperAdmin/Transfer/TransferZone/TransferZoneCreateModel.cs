namespace Application.Models.SuperAdmin.Transfer.TransferZone;

public class TransferZoneCreateModel
{
    public string Name { get; set; }
    public DateTimeOffset? TimeOffset { get; set; }
    public int CityId { get; set; }

    public List<Guid>? Places { get; set; }
}
