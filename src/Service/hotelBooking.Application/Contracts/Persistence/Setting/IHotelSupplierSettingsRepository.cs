using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Settings.DatabaseModel;


namespace hotelBooking.Application.Contracts.Persistence.Setting
{
    public interface IHotelSupplierSettingsRepository : IRepositoryBase<HotelSupplierSettings>
    {
        Task<List<HotelSupplierSettings>> GetALlSupplierInternalHotel();
    }
}
