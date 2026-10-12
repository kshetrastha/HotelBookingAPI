namespace Application.Models.SuperAdmin.Transfer.TransferZone;

public class TransferZoneUpdateModel : TransferZoneCreateModel
{
    public Guid Id { get; set; }
    public bool IsActive { get; set; }
}
