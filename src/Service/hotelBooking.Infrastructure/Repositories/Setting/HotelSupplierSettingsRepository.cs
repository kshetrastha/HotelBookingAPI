using hotelBooking.Application.Contracts.Persistence.Setting;
using hotelBooking.Domain.Entities.Settings.DatabaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace hotelBooking.Infrastructure.Repositories.Setting
{
    public class HotelSupplierSettingsRepository : RepositoryBase<HotelSupplierSettings>, IHotelSupplierSettingsRepository
    {
        private readonly RepositoryContext _db;
        public HotelSupplierSettingsRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
            _db = repositoryContext;
        }

        public async Task<List<HotelSupplierSettings>> GetALlSupplierInternalHotel()
        {
            var data = await _db.HotelSupplierSettings.Where(a => a.IsActive && !a.IsDeleted)
                .Include(a => a.InternalHotels.Where(c => c.IsActive && !c.IsDeleted)).ToListAsync();
            return data;

        }
    }
}
