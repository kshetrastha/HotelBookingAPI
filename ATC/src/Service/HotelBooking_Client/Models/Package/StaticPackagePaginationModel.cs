using HotelBooking_Client.Models.Common;

namespace HotelBooking_Client.Models.Package;

public class StaticPackagePaginationModel : BasicPackageSearchModel
{
    public int PageNum { get; set; } = 1;
    public int TotalRows { get; set; }
    public string? Keyword { get; set; }
    public List<FeaturedPackageDto> DataList { get; set; }
}
