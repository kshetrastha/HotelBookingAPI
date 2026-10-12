using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.GuideAndTips.Queries.GetPaginatedTour;
using hotelBooking.Application.Features.GuideAndTips.Queries.GetPaginatedTour.Dto;
using hotelBooking.Application.Features.GuideAndTips.Queries.GetTourById;
using hotelBooking.Domain.Entities.GuideAndTips.DatabaseModel;
using hotelBooking.Domain.Entities.GuideAndTips.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.GuideAndTips
{
    public interface ITourGuideRepository : IRepositoryBase<TourGuide>
    {
        Task<TourGuideDto> GetDetail(GetTourByIdQuery request);
        Task<TourPaginationModel> GetList(GetPaginatedTourQuery request);
    }
}
