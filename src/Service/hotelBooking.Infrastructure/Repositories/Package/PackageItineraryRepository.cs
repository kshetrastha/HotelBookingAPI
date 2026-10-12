using Dapper;
using hotelBooking.Application.Contracts.Persistence.Package;
using hotelBooking.Domain.Entities.Package.DatabaseModel;
using hotelBooking.Domain.Entities.Package.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.Package;
public class PackageItineraryRepository : RepositoryBase<PackageItinerary>, IPackageItineraryRepository
{
    private readonly RepositoryContext _db;

    public PackageItineraryRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
    {
        _db = repositoryContext;
    }

    public async Task<PackageItineraryDto> Detail(Guid Id)
    {
        var existingData = FindByCondition(x => x.StaticDetailId == Id, false).ToList();
        if(!existingData.Any())
        {
            Create(new PackageItinerary() { StaticDetailId = Id });
            await _db.SaveChangesAsync();
        }
        PackageItineraryDto data = new();
        var prms = CreateDynamicParameters();
        QueryBuilder query = new QueryBuilder();
        query.Columns = new string[]
        {
            "pi.Id, pi.Description, pi.FileDetailId, pi.StaticDetailId, fd.FileURL",
        };
        query.Table = "Package.Itinerary pi";
        query.JoinCluses.Add(new QueryJoinClause()
        {
            JoinMethod = JoinOptions.LeftJoin,
            Subject = $"Media.FileDetail fd",
            Criteria = "pi.FileDetailId = fd.Id AND fd.IsActive = 1 AND fd.IsDeleted = 0"
        });

        query.Conditions.Add(new QueryCondition()
        {
            Operation = Logic.AND,
            Condition = $"(pi.StaticDetailId = '{Id}') "
        });

        StringBuilder sql = new StringBuilder();
        sql.Append(query.BuildQuery());
        using (var connection = CreateConnection())
        {
            data = await connection.QuerySingleAsync<PackageItineraryDto>(sql.ToString(), prms, commandType: CommandType.Text);
        }
        return data;
    }
}
