using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Package.DatabaseModel;

[Table("StaticPrice", Schema = "Package")]
public class StaticPackagePrice : EntityBase
{
    public decimal? Cost { get; set; }
    public decimal? Markup { get; set; }
    public bool IsMarkupPercentage { get; set; }
    public decimal? Selling { get; set; }

    public virtual StaticDetail StaticDetail { get; set; } = null!;
    public Guid StaticDetailId { get; set; }

    public virtual MasterPriceField MasterPrice { get; set; } = null!;
    public Guid MasterPriceId { get; set; }
}
