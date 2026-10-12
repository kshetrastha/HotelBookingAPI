using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Destination.DataTransferObjects;

namespace hotelBooking.Application.Features.Destination.Queries.PopularDestinationPaginated.Dto
{
    public class PopularDestinationPaginationDto : PaginationModel
    {
        public PopularDestinationPaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            DataList = new List<PopularDestinationListDto>();
        }
        public List<PopularDestinationListDto> DataList { get; set; }
    }
}
