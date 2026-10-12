using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;

namespace hotelBooking.Application.Features.Master.Queries.GetClientTypeList.Dto
{
    public class ClientTypePaginationDto : PaginationModel
    {
        public ClientTypePaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            ClientTypeList = new List<ClientTypeDto>();
        }
        public List<ClientTypeDto> ClientTypeList { get; set; }
    }
}
