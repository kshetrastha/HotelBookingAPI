using hotelBooking.Domain.Entities.Cregis.DatabaseEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Contracts.Infrastructure.PaymentIntegrations
{
    public interface IClientGVCTokenAddressRepository
    {
        Task<Guid> CreateAsync(ClientGVCTokenAddress entity);
        Task<ClientGVCTokenAddress> GetByClientIdAsync(string clientId);

    }
}
