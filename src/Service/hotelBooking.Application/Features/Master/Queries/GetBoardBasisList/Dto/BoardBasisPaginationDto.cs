using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;

namespace hotelBooking.Application.Features.Master.Queries.GetBoardBasisList.Dto
{
    public class BoardBasisPaginationDto : PaginationModel
    {
        public BoardBasisPaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            BoardBasisList = new List<BoardBasisDto>();
        }
        public List<BoardBasisDto> BoardBasisList { get; set; }
    }
}
