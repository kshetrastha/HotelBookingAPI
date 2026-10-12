using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.GlobalConfiguration.Queries.GetAllCommission;
using hotelBooking.Domain.Entities.GlobalSettings.DatabaseModel;
using hotelBooking.Domain.Entities.GlobalSettings.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.GlobalSettings
{
    public interface IHotelCommissionRepository : IRepositoryBase<HotelCommission>
    {
        Task<List<HotelCommissionDto>> UpdateNewAndGetAll(GetAllCommissionQuery request);
    }
}
