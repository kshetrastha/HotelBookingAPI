using hotelBooking.Application.Contracts.Persistence.Transfer;
using hotelBooking.Domain.Entities.Transfer.DatabaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;

namespace hotelBooking.Infrastructure.Repositories.Transfer;
public class TransferCancellationRepository : RepositoryBase<TransferCancellation>, ITransferCancellationRepository
{
    public TransferCancellationRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
    {
    }
}
