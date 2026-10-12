namespace hotelBooking.Domain.Entities.Client.DataTransferObjects;
public class TransferPriceListDto
{
    public List<ClientPerServicePrice> PerService { get; set; }
    public ClientSICPrice? SICPrice { get; set; }
    public ClientPriceRange? PriceRange { get; set; }
}

public class ClientPerServicePrice
{
    public Guid Id { get; set; }
    public Guid TransferVehicleTypeId { get; set; }
    public string Name { get; set; } = default!;
    public decimal Price { get; set; }
    public int MinPax { get; set; }
    public int MaxPax { get; set; }
}

public class ClientSICPrice
{
    public Guid Id { get; set; }
    public Guid TransferVehicleTypeId { get; set; }
    public decimal PerAdult { get; set; }
    public decimal PerChild { get; set; }
}

public class ClientPriceRange
{
    public Guid Id { get; set; }
    public Guid TransferVehicleTypeId { get; set; }
    public decimal PerAdult { get; set; }
    public decimal PerChild1 { get; set; }
    public decimal PerChild2 { get; set; }
}
