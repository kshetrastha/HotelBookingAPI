using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Forex.DataTransferObjects;

namespace hotelBooking.Application.Features.Forex.Queries.CurrencyRateList.Dto;

public class CurrencyRatePaginationDto : PaginationModel
{
    public CurrencyRatePaginationDto(PaginationSetting setting)
    {
        PaginationSetting = setting;
        DataList = new List<CurrencyRateDto>();
    }

    public List<CurrencyRateDto> DataList { get; set; }
}
