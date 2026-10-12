namespace HotelBooking_Client.Models.Transfer;

public class TransferPriceListModel
{
    public List<TransferPerServicePrice> PerService { get; set; }
    public TransferSICPrice? SICPrice { get; set; }
    public TransferPriceRange? PriceRange { get; set; }
}

public class TransferPerServicePrice
{
    public Guid Id { get; set; }
    public Guid TransferVehicleTypeId { get; set; }
    public string Name { get; set; } = default!;
    public decimal Price { get; set; }
    public int MinPax { get; set; }
    public int MaxPax { get; set; }
}

public class TransferSICPrice
{
    public Guid Id { get; set; }
    public Guid TransferVehicleTypeId { get; set; }
    public decimal PerAdult { get; set; }
    public decimal PerChild { get; set; }
}

public class TransferPriceRange
{
    public Guid Id { get; set; }
    public Guid TransferVehicleTypeId { get; set; }
    public decimal PerAdult { get; set; }
    public decimal PerChild1 { get; set; }
    public decimal PerChild2 { get; set; }
}