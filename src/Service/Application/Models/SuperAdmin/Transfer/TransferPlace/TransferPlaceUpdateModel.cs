namespace Application.Models.SuperAdmin.Transfer.TransferPlace;

public class TransferPlaceUpdateModel : TransferPlaceCreateModel
{
    public Guid Id { get; set; }
    public bool IsActive { get; set; }
}
