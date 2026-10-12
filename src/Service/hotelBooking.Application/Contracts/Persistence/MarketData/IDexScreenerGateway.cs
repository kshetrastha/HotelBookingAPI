using hotelBooking.Shared.DexScreenerModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Contracts.Persistence.MarketData
{
    public interface IDexScreenerGateway
    {
        Task<DexPairDto?> GetTokenPairAsync(string chainId, string tokenAddress, CancellationToken ct);
        Task<DexPairDto?> GetTokenPairAsync(CancellationToken ct);
    }
}
