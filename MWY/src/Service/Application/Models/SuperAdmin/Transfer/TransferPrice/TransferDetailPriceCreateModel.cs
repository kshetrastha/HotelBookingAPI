using Application.Models.SuperAdmin.Transfer.TransferDetail;

namespace Application.Models.SuperAdmin.Transfer.TransferPrice;

public class TransferDetailPriceCreateModel
{
    public string Title { get; set; }

    public DateOnly SaleStartDate { get; set; }
    public DateOnly SaleEndDate { get; set; }
    public DateOnly TravelStart { get; set; }
    public DateOnly TravelEnd { get; set; }

    public Guid TransferDetailId { get; set; }

    public List<TransferPricePerServiceModel> TransferPricePerService { get; set; } = new();
    public List<TransferSICPriceModel> TransferSICPrice { get; set; } = new();
    public List<TransferPriceRangeModel> TransferPriceRange { get; set; } = new();
}

public class TransferPricePerServiceModel
{
    public Guid Id { get; set; }
    public bool IsForPackageAndQuotation { get; set; }
    public decimal? CostPrice { get; set; }
    public decimal? SellingPrice { get; set; }
    public Guid TransferVehicleTypeId { get; set; }
    public Guid TransferDetailPriceId { get; set; }
}

public class TransferSICPriceModel
{
    public Guid Id { get; set; }
    public bool IsForPackageAndQuotation { get; set; }
    public decimal? CostPerAdult { get; set; }
    public decimal? CostPerChild { get; set; }
    public decimal? SellingPerAdult { get; set; }
    public decimal? SellingPerChild { get; set; }
    public decimal? Breakeven { get; set; }
    public Guid TransferVehicleTypeId { get; set; }
    public Guid TransferDetailPriceId { get; set; }
}

public class TransferPriceRangeModel
{
    public Guid Id { get; set; }
    public bool IsForPackageAndQuotation { get; set; }
    public int MinRange { get; set; }
    public int MaxRange { get; set; }
    public decimal? CostPerAdult { get; set; }
    public decimal? CostPerChild1 { get; set; }
    public decimal? CostPerChild2 { get; set; }
    public decimal? SellingPerAdult { get; set; }
    public decimal? SellingPerChild1 { get; set; }
    public decimal? SellingPerChild2 { get; set; }
    public Guid TransferVehicleTypeId { get; set; }
    public Guid TransferDetailPriceId { get; set; }
}

public class TransferPriceCreateModelWithVehicleType : TransferDetailPriceCreateModel
{
    public List<TransferVehicleTypeDto> VehicleList { get; set; } = new();
}
