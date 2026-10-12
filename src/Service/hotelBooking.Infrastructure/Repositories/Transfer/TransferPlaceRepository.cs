using Dapper;
using hotelBooking.Application.Contracts.Persistence.Transfer;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Application.Features.Transfer.Queries.TransferPlaceList;
using hotelBooking.Application.Features.Transfer.Queries.TransferPlaceList.Dto;
using hotelBooking.Application.Features.Transfer.Queries.TransferPlaceSearch;
using hotelBooking.Domain.Entities.Region.DataTransferObjects;
using hotelBooking.Domain.Entities.Transfer.DatabaseModel;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.Transfer;
public class TransferPlaceRepository : RepositoryBase<TransferPlace>, ITransferPlaceRepository
{
    public TransferPlaceRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
    {
    }

    public async Task<TransferPlaceDto> Detail(Guid Id)
    {
        try
        {
            var prms = CreateDynamicParameters();
            QueryBuilder query = new QueryBuilder();
            query.Columns = new string[]
            {
                   "tp.Id, tp.Name, tp.AlternativeName, tp.CityId, tp.IsActive, ct.CityName",
            };
            query.Table = "Transfer.Place tp";
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Region.City ct",
                Criteria = "ct.Id = tp.CityId"
            });
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"(tp.Id = '{Id}')"
            });

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(query.BuildQuery());
            using (var connection = CreateConnection())
            {
                var ds = await connection.QuerySingleAsync<TransferPlaceDto>(sql.ToString(), prms, commandType: CommandType.Text);
                return ds;
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<List<RegionDropdownModel>> GetCities(string? Keyword)
    {
        try
        {
            var prms = CreateDynamicParameters();
            QueryBuilder query = new QueryBuilder();
            query.Columns = new string[]
            {
                   "DISTINCT ct.Id, ct.CityName as Text",
            };
            query.Table = "Transfer.Place tp";
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Region.City ct",
                Criteria = "ct.Id = tp.CityId"
            });

            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "(ct.CityName Like @Keyword)"
            });
            prms.Add("Keyword", "%" + Keyword + "%");

            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "(tp.IsDeleted=0)"
            });

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(query.BuildQuery());
            using (var connection = CreateConnection())
            {
                var ds = await connection.QueryMultipleAsync(sql.ToString(), prms, commandType: CommandType.Text);
                return ds.Read<RegionDropdownModel>().ToList();
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<List<ParentDropdownModel>> GetData(TransferPlaceSearchQuery model)
    {
        try
        {
            var prms = CreateDynamicParameters();
            QueryBuilder query = new QueryBuilder();
            query.Columns = new string[]
            {
                   "Id, Name",
            };
            query.Table = "Transfer.Place";
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"(CityId = {model.CityId})"
            });
            if (!string.IsNullOrWhiteSpace(model.Keyword))
            {
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(Name Like @Keyword)"
                });
                prms.Add("Keyword", "%" + model.Keyword + "%");
            }
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "(IsDeleted=0)"
            });

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(query.BuildQuery());
            using (var connection = CreateConnection())
            {
                var ds = await connection.QueryMultipleAsync(sql.ToString(), prms, commandType: CommandType.Text);
                return ds.Read<ParentDropdownModel>().ToList();
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<TransferPlacePaginationDto> GetList(TransferPlaceListQuery model)
    {
        var data = new TransferPlacePaginationDto(model.PaginationSetting);
        try
        {
            var ord = model.PaginationSetting.OrderBy;
            if (string.IsNullOrWhiteSpace(model.PaginationSetting.OrderBy))
                ord = "tp.Id";
            var prms = CreateDynamicParameters();
            QueryBuilder query = new QueryBuilder();
            query.Columns = new string[]
            {
                    "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (model.PaginationSetting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
                   "tp.Id, tp.Name, tp.AlternativeName, tp.CityId, tp.IsActive, ct.CityName",
            };
            query.Table = "Transfer.Place tp";
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Region.City ct",
                Criteria = "ct.Id = tp.CityId"
            });
            if (!string.IsNullOrWhiteSpace(model.Keyword))
            {
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(tp.Name Like @Keyword)"
                });
                prms.Add("Keyword", "%" + model.Keyword + "%");
            }
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "(tp.IsDeleted=0)"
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
                data.DataList = ds.Read<TransferPlaceDto>().ToList();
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
