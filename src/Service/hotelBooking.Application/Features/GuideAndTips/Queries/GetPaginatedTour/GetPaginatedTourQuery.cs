using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.GuideAndTips.Queries.GetPaginatedTour.Dto;
using MediatR;

namespace hotelBooking.Application.Features.GuideAndTips.Queries.GetPaginatedTour
{
    public class GetPaginatedTourQuery : PaginationModel, IRequest<ResponseModel<TourPaginationModel>>
    {
        public string? Origin { get; set; }
        public string? Keyword { get; set; }
    }
}
