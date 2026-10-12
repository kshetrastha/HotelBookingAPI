using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;

namespace hotelBooking.Application.Features.Transfer.Queries.TransferDetailList.Dto;
public class TransferDetailPaginationDto : PaginationModel
{
    public TransferDetailPaginationDto(PaginationSetting setting)
    {
        PaginationSetting = setting;
        DataList = new List<TransferDetalListDto>();
    }
    public List<TransferDetalListDto> DataList { get; set; }
}

public class TransferDetalListDto
{
    public Guid Id { get; set; }

    public string Name { get; set; }
    public string Code { get; set; }
    public DateOnly SaleStartDate { get; set; }
    public DateOnly SaleEndDate { get; set; }
    public DateOnly TravelStart { get; set; }
    public DateOnly TravelEnd { get; set; }

    public string CityFromName { get; set; }
    public string CityToName { get; set; }
    public bool IsActive { get; set; }
}
