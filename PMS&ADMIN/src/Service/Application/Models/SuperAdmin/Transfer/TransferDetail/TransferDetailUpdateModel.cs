namespace Application.Models.SuperAdmin.Transfer.TransferDetail;

public class TransferDetailUpdateModel : TransferDetailCreateModel
{
    public Guid Id { get; set; }
    public bool IsActive { get; set; }
}
