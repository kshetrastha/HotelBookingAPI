using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Transfer.DatabaseModel;

[Table("Price", Schema = "Transfer")]
public class TransferDetailPrice : EntityBase
{
    public string Title { get; set; }

    public DateOnly SaleStartDate { get; set; }
    public DateOnly SaleEndDate { get; set; }
    public DateOnly TravelStart { get; set; }
    public DateOnly TravelEnd { get; set; }

    [ForeignKey("TransferDetailId")]
    public TransferDetail TransferDetail { get; set; }
    public Guid TransferDetailId { get; set; }

    public virtual ICollection<TransferPricePerService> TransferPricePerService { get; set; }
    public virtual ICollection<TransferSICPrice> TransferSICPrice { get; set; }
    public virtual ICollection<TransferPriceRange> TransferPriceRange { get; set; }
}
