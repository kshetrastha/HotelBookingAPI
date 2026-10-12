namespace HotelBooking_Client.Models.Transfer;

public class TransferDetailSearchModel : TransferSearchModel
{
    public Guid Id { get; set; }
}

public class TransferPriceSearchModel
{
    public Guid Id { get; set; }
    public DateOnly CheckInDate { get; set; }
    public int Adult { get; set; }
    public int Child { get; set; }
}
