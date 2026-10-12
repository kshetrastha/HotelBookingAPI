using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Master.Queries.GetMealTypeList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetMealTypeList
{
    public class GetMealTypeListQuery : PaginationModel, IRequest<ResponseModel<MealTypePaginationDto>>
    {
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
    }
}
