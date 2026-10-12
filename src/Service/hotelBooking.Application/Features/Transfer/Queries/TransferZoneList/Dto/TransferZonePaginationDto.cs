using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;

namespace hotelBooking.Application.Features.Transfer.Queries.TransferZoneList.Dto;
public class TransferZonePaginationDto : PaginationModel
{
    public TransferZonePaginationDto(PaginationSetting setting)
    {
        PaginationSetting = setting;
        DataList = new List<TransferZoneDto>();
    }
    public List<TransferZoneDto> DataList { get; set; }
}