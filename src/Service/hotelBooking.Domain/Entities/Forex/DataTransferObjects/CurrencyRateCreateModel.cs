namespace hotelBooking.Domain.Entities.Forex.DataTransferObjects;

public class CurrencyRateCreateModel
{
    public string Currency { get; set; } = null!;
    public decimal Rate { get; set; }
    public int? CountryId { get; set; }
}
