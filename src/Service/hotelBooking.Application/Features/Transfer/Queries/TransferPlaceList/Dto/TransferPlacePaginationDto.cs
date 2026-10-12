using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;

namespace hotelBooking.Application.Features.Transfer.Queries.TransferPlaceList.Dto;
public class TransferPlacePaginationDto : PaginationModel
{
    public TransferPlacePaginationDto(PaginationSetting setting)
    {
        PaginationSetting = setting;
        DataList = new List<TransferPlaceDto>();
    }
    public List<TransferPlaceDto> DataList { get; set; }
}
