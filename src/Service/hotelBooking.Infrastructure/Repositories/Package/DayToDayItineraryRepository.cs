using hotelBooking.Application.Contracts.Persistence.Package;
using hotelBooking.Domain.Entities.Package.DatabaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;

namespace hotelBooking.Infrastructure.Repositories.Package;
public class DayToDayItineraryRepository : RepositoryBase<DayToDayItinerary>, IDayToDayItineraryRepository
{
    public DayToDayItineraryRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
    {
    }
}
