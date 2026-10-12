using Dapper;
using hotelBooking.Application.Contracts.Persistence.PackageMaster;
using hotelBooking.Application.Features.PackageMaster.Queries.VehicleTypeList;
using hotelBooking.Application.Features.PackageMaster.Queries.VehicleTypeList.Dto;
using hotelBooking.Domain.Entities.PackageMaster.DatabaseModel;
using hotelBooking.Domain.Entities.PackageMaster.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.PackageMaster;
public class VehicleTypeRepository : RepositoryBase<VehicleType>, IVehicleTypeRepository
{
    private readonly RepositoryContext _db;

    public VehicleTypeRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
    {
        _db = repositoryContext;
    }

    public async Task<VehicleType> Detail(Guid Id)
    {
        var data = await _db.VehicleType.Where(x => x.Id == Id).Include(x => x.PaxRange.Where(x => x.IsActive && !x.IsDeleted)).FirstOrDefaultAsync();
        return data;
    }

    public async Task<VehicleTypeDto> DetailDto(Guid Id)
    {
        var data = await _db.VehicleType.Where(x => x.Id == Id)
            .Include(x => x.PaxRange.Where(x => x.IsActive && !x.IsDeleted))
            .Include(x => x.ProductCategory).Select(x => new VehicleTypeDto()
            {
                Id = x.Id,
                MaxPax = x.MaxPax,
                MinPax = x.MinPax,
                Name = x.Name,
                ProductCategoryId = x.ProductCategoryId,
                ProductCategory = x.ProductCategory.Name,
                IsActive = x.IsActive,
                PaxRange = x.PaxRange.Where(px=> px.IsActive && !px.IsDeleted).Select(px => new PaxRangeDto()
                {
                    Id = px.Id,
                    From = px.From,
                    To = px.To,
                    Name = px.Name,
                    VehicleTypeId = px.VehicleTypeId
                }).ToList()
            }).FirstOrDefaultAsync();
        return data;
    }

    public async Task<int> Delete(Guid Id)
    {
        try
        {
            string _selectQuery = "Update Master.VehicleType set IsDeleted=1 Where Id = @Id";
            var parameters = new DynamicParameters();
            parameters.Add("Id", Id, DbType.Guid);
            using (var connection = CreateConnection())
            {
                return (await connection.ExecuteAsync(_selectQuery, parameters));
            }
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<VehicleTypePaginationDto> GetList(VehicleTypeListQuery model)
    {
        var data = new VehicleTypePaginationDto(model.PaginationSetting);
        try
        {
            var ord = model.PaginationSetting.OrderBy;
            if (string.IsNullOrWhiteSpace(model.PaginationSetting.OrderBy))
                ord = "vt.Id";
            var prms = CreateDynamicParameters();
            QueryBuilder query = new QueryBuilder();
            query.Columns = new string[]
            {
                    "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (model.PaginationSetting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
                   "vt.Id, vt.Name, vt.MinPax, vt.MaxPax, vt.IsActive, vt.ProductCategoryId, ct.Name as ProductCategory",
            };
            query.Table = "Master.VehicleType vt";
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Master.Category ct",
                Criteria = "ct.Id = vt.ProductCategoryId"
            });
            if (!string.IsNullOrWhiteSpace(model.Keyword))
            {
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(vt.Name Like @Keyword)"
                });
                prms.Add("Keyword", "%" + model.Keyword + "%");
            }
            if (model.ActiveStatus > 0)
            {
                var statusCheck = model.ActiveStatus == 1 ? "1" : "0";
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = $"(vt.IsActive={statusCheck})"
                });
            }
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "(vt.IsDeleted=0)"
            });
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(";WITH PAGED AS (");
            sql.AppendLine(query.BuildQuery());
            sql.AppendLine(")");
            sql.AppendLine("SELECT * FROM PAGED WHERE SNO BETWEEN @start_row AND @end_row;");
            sql.AppendLine(query.BuildCountQuery());
            prms.Add("start_row", (model.PaginationSetting.PageNum - 1) * model.PaginationSetting.PageSize + 1);
            prms.Add("end_row", model.PaginationSetting.PageNum * model.PaginationSetting.PageSize);

            using (var connection = CreateConnection())
            {
                var ds = await connection.QueryMultipleAsync(sql.ToString(), prms, commandType: CommandType.Text);
                data.DataList = ds.Read<VehicleTypeDto>().ToList();
                data.PaginationSetting.TotalRows = ds.Read<int>().Single();
            }
            return data;
        }
        catch (Exception)
        {
            throw;
        }
    }
}
