using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;

namespace hotelBooking.Application.Features.Package.Queries.StaticPackageList.Dto;
public class StaticPackagePaginationDto : PaginationModel
{
    public StaticPackagePaginationDto(PaginationSetting setting)
    {
        PaginationSetting = setting;
        DataList = new List<StaticPackageListDto>();
    }
    public List<StaticPackageListDto> DataList { get; set; }
}

public class StaticPackageListDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }
    public int Days { get; set; }
    public int Night { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string CountryName { get; set; }
    public bool IsActive { get; set; }
}
