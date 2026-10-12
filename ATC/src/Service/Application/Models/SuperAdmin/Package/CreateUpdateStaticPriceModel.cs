namespace Application.Models.SuperAdmin.Package;

public class CreateUpdateStaticPriceModel
{
    public Guid Id { get; set; }
    public Guid MasterPriceId { get; set; }
    public Guid StaticDetailId { get; set; }
    public decimal? Cost { get; set; }
    public decimal? Markup { get; set; }
    public bool IsMarkupPercentage { get; set; }
    public decimal? Selling { get; set; }
}
