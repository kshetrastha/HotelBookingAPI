namespace hotelBooking.Shared.Currency
{
    public class RequestCurrencyContext
    {      
        public string Currency { get; set; } = "MYR";
        public string Symbol { get; set; } = "MY";
        public decimal ConversionRate { get; set; } = 1;

    }
}
