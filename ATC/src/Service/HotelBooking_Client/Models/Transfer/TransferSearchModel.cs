namespace HotelBooking_Client.Models.Transfer;

public class TransferSearchModel
{
    public DateOnly CheckInDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    public int Adult { get; set; } = 2;
    public int Child { get; set; }
    public int PageNum { get; set; } = 1;
    public string? From { get; set; }
    public string? FromName { get; set; }
    public string? To { get; set; }
    public string? ToName { get; set; }
    public TimeOnly CheckInTime { get; set; }
}
