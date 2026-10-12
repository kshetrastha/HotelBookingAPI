namespace hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
public class ClientTransferListModel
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
