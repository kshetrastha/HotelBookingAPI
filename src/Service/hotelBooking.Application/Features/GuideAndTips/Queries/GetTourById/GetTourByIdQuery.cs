using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.GuideAndTips.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.GuideAndTips.Queries.GetTourById
{
    public class GetTourByIdQuery : IRequest<ResponseModel<TourGuideDto>>
    {
        public Guid Id { get; set; }
        public string? Origin { get; set; }
    }
}
