using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.PopularLandmarkList;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;

namespace hotelBooking.Application.Contracts.Persistence.Hotel
{
    public interface IPopularLandmarkRepository : IRepositoryBase<PopularLandmark>
    {
        Task<List<PopularLandmarkDto>> GetList(GetPopularLandmarkListQuery request);
    }
}
