namespace hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
public class TransferZoneDto : TransferZoneCreateModel
{
    public Guid Id { get; set; }
    public string CityName { get; set; }
    public bool IsActive { get; set; }
}
