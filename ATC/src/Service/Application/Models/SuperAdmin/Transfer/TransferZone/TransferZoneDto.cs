namespace Application.Models.SuperAdmin.Transfer.TransferZone;

public class TransferZoneDto : TransferZoneUpdateModel
{
    public string CityName { get; set; }
    public string ActiveClass
    {
        get
        {
            return IsActive ? "success" : "danger";
        }
    }
    public string ActiveText
    {
        get
        {
            return IsActive ? "Active" : "Inactive";
        }
    }
}
