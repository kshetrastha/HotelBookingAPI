namespace Application.Models.SuperAdmin.Package;

public class StaticPackagePriceModel
{
    public Guid Id { get; set; }
    public List<MasterPriceFieldDto>? PriceField { get; set; } = new();
    public List<CreateUpdateStaticPriceModel> PriceList { get; set; }
}
