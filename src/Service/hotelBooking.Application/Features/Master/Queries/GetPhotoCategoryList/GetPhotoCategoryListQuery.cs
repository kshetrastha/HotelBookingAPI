using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Master.Queries.GetPhotoCategoryList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetPhotoCategoryList
{
    public class GetPhotoCategoryListQuery : PaginationModel, IRequest<ResponseModel<PhotoCategoryPaginationDto>>
    {
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }

    }
}
