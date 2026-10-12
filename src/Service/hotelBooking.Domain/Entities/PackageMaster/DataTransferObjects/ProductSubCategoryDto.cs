using hotelBooking.Domain.Common.CommonDto;

namespace hotelBooking.Domain.Entities.PackageMaster.DataTransferObjects;
public class ProductSubCategoryDto : MasterDto
{
    public Guid ProductCategoryId { get; set; }
    public string Category { get; set; }
}
