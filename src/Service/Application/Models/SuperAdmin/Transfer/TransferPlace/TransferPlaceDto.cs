namespace Application.Models.SuperAdmin.Transfer.TransferPlace;

public class TransferPlaceDto : TransferPlaceUpdateModel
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
