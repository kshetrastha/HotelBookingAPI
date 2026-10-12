using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Master.Queries.GetBeddingTypeList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetBeddingTypeList
{
    public class GetBeddingTypeListQuery : PaginationModel,IRequest<ResponseModel<BeddingTypePaginationDto>>
    {
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }

    }
}
