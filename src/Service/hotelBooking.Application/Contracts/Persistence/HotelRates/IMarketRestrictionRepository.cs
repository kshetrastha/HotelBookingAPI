using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.HotelRates.Queries.GetMarketRestriction;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using hotelBooking.Domain.Entities.RoomRates.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.HotelRates
{
    public interface IMarketRestrictionRepository : IRepositoryBase<MarketRestriction>
    {
        Task AddNewData(Guid ratePlanId);
        Task<List<MarketRestrictionDto>> GetList(GetMarketRestrictionQuery request);
    }
}
