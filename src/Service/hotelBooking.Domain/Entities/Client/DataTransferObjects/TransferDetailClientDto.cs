namespace hotelBooking.Domain.Entities.Client.DataTransferObjects;
public class TransferDetailClientDto
{
    public Guid Id { get; set; }

    public string Name { get; set; }
    public string Code { get; set; }

    public int MinAdt { get; set; }
    public int MaxAdt { get; set; }
    public int MinChld { get; set; }
    public int MaxChld { get; set; }

    public string? Highlight { get; set; }
    public string? Description { get; set; }
    public string? ImportantNote { get; set; }
    public string? TermsAndCondition { get; set; }
    public string? Inclusion { get; set; }
    public string? Exclusion { get; set; }
    public double PerAdult { get; set; }
    public double PerChild1 { get; set; }
    public double PerChild2 { get; set; }
    public TransferPriceListDto Price { get; set; }
}
