using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Master.Queries.GetBoardBasisList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetBoardBasisList
{
    public class GetBoardBasisListQuery : PaginationModel,IRequest<ResponseModel<BoardBasisPaginationDto>>
    {
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }

    }
}
