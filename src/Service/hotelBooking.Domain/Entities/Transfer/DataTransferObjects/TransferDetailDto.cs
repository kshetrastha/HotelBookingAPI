namespace hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
public class TransferDetailDto : TransferDetailCreateModel
{
    public Guid Id { get; set; }
    public string CityFromName { get; set; }
    public string CityToName { get; set; }
    public bool IsActive { get; set; }
}
