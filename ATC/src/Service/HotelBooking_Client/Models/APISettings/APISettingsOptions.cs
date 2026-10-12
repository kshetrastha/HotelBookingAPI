namespace HotelBooking_Client.Models.APISettings
{
    public class APISettingsOptions
    {
        public string BaseURL { get; init; } = string.Empty!;
        public string APIKey { get; set; } = string.Empty!;


    }
    public class ApplicationSettings
    {
        public string Currency { get; set;  } = string.Empty!;
    }
}
