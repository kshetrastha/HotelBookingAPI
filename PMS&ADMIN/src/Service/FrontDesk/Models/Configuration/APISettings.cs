namespace FrontDesk.Models.Configuration;

public class APISettings
{
    public string BaseURL { get; init; }
    public string APIKey { get; set; } = string.Empty!;

}