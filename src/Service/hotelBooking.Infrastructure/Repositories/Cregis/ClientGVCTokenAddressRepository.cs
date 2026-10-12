using hotelBooking.Application.Contracts.Infrastructure.PaymentIntegrations;
using hotelBooking.Domain.Entities.Cregis.DatabaseEntity;
using hotelBooking.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Infrastructure.Repositories.Cregis
{
    public class ClientGVCTokenAddressRepository : IClientGVCTokenAddressRepository
    {
        private readonly RepositoryContext _db;

        public ClientGVCTokenAddressRepository(RepositoryContext db)
        {
            _db = db;
        }

        public async Task<Guid> CreateAsync(ClientGVCTokenAddress entity)
        {
            await _db.ClientGVCTokenAddresses.AddAsync(entity);
            await _db.SaveChangesAsync();
            return entity.Id;
        }

        public async Task<ClientGVCTokenAddress> GetByClientIdAsync(string clientId)
        {
            try
            {
                return await _db.ClientGVCTokenAddresses
                    .FirstOrDefaultAsync(c => c.ClientId == clientId) ?? new();
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
