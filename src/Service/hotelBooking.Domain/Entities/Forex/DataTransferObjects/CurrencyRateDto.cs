namespace hotelBooking.Domain.Entities.Forex.DataTransferObjects;

public class CurrencyRateDto : CurrencyRateCreateModel
{
    public Guid Id { get; set; }
    public bool IsActive { get; set; }
    public string? CountryName { get; set; }
}
