using Dapper;
using hotelBooking.Application.Contracts.Persistence.PackageMaster;
using hotelBooking.Application.Features.PackageMaster.Queries.SubCategoryList;
using hotelBooking.Application.Features.PackageMaster.Queries.SubCategoryList.Dto;
using hotelBooking.Domain.Entities.PackageMaster.DatabaseModel;
using hotelBooking.Domain.Entities.PackageMaster.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.PackageMaster;
public class ProductSubCategoryRepository : RepositoryBase<ProductSubCategory>, IProductSubCategoryRepository
{
    public ProductSubCategoryRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
    {
    }

    public async Task<int> Delete(Guid Id)
    {
        try
        {
            string _selectQuery = "Update Master.SubCategory set IsDeleted=1 Where Id = @Id";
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

    public async Task<ProductSubCategoryDto> Detail(Guid Id)
    {
        try
        {
            string _selectQuery = "SELECT * FROM Master.SubCategory Where Id = @Id";
            var parameters = new DynamicParameters();
            parameters.Add("Id", Id, DbType.Guid);
            using (var connection = CreateConnection())
            {
                return (await connection.QueryFirstAsync<ProductSubCategoryDto>(_selectQuery, parameters));
            }
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<SubCategoryPaginationDto> GetList(SubCategoryListQuery model)
    {
        var data = new SubCategoryPaginationDto(model.PaginationSetting);
        try
        {
            var ord = model.PaginationSetting.OrderBy;
            if (string.IsNullOrWhiteSpace(model.PaginationSetting.OrderBy))
                ord = "sc.Id";
            var prms = CreateDynamicParameters();
            QueryBuilder query = new QueryBuilder();
            query.Columns = new string[]
            {
                    "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (model.PaginationSetting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
                   "sc.*,ct.Name as Category",
            };
            query.Table = "Master.SubCategory sc";

            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Master.Category ct",
                Criteria = "ct.Id = sc.ProductCategoryId"
            });

            if (!string.IsNullOrWhiteSpace(model.Keyword))
            {
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(sc.Name Like @Keyword)"
                });
                prms.Add("Keyword", "%" + model.Keyword + "%");
            }
            if (model.ActiveStatus > 0)
            {
                var statusCheck = model.ActiveStatus == 1 ? "1" : "0";
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = $"(sc.IsActive={statusCheck})"
                });
            }
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "(sc.IsDeleted=0)"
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
                data.DataList = ds.Read<ProductSubCategoryDto>().ToList();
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
