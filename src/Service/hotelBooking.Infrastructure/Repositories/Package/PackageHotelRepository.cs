using Dapper;
using hotelBooking.Application.Contracts.Persistence.Package;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Application.Features.Package.Queries.PackageHotelList;
using hotelBooking.Application.Features.Package.Queries.StaticPackageList.Dto;
using hotelBooking.Domain.Entities.Package.DatabaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.Package;
public class PackageHotelRepository : RepositoryBase<PackageHotel>, IPackageHotelRepository
{
    public PackageHotelRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
    {
    }

    public async Task<List<ParentDropdownModelWithSelection>> Dropdown(PackageHotelListQuery model)
    {
        var data = new List<ParentDropdownModelWithSelection>();
        try
        {
            var prms = CreateDynamicParameters();
            QueryBuilder query = new QueryBuilder();
            query.Columns = new string[]
            {
                    "hd.Id,hd.Name,~ph.IsDeleted as IsSelected",
            };
            query.Table = "Hotel.HotelDetails hd";
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"Package.Hotel ph",
                Criteria = "ph.HotelDetailsId = hd.Id"
            });
            if (!string.IsNullOrWhiteSpace(model.Keyword))
            {
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(hd.Name Like @Keyword)"
                });
                prms.Add("Keyword", "%" + model.Keyword + "%");
            }

            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"(ph.StaticDetailId is null OR ph.StaticDetailId='{model.PackageId}')"
            });

            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "(hd.IsDeleted=0)"
            });

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(query.BuildQuery());

            using (var connection = CreateConnection())
            {
                var ds = await connection.QueryMultipleAsync(sql.ToString(), prms, commandType: CommandType.Text);
                data = ds.Read<ParentDropdownModelWithSelection>().ToList();
            }
            return data;
        }
        catch (Exception ex)
        {
            throw;
        }
    }
}
