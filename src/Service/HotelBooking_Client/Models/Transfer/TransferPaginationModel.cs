namespace HotelBooking_Client.Models.Transfer;

public class TransferPaginationModel : TransferSearchModel
{
    public int TotalRows { get; set; }
    public List<TransferListModel> DataList { get; set; }
}

public class TransferListModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }
    public string Description { get; set; }
    public double PerAdult { get; set; }
    public double PerChild1 { get; set; }
    public double PerChild2 { get; set; }
    public string FileURL { get; set; }
}
