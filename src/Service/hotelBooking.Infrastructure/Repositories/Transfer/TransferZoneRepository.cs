using Dapper;
using hotelBooking.Application.Contracts.Persistence.Transfer;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Application.Features.Transfer.Queries.TransferZoneList;
using hotelBooking.Application.Features.Transfer.Queries.TransferZoneList.Dto;
using hotelBooking.Domain.Entities.Transfer.DatabaseModel;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.Transfer;
public class TransferZoneRepository : RepositoryBase<TransferZone>, ITransferZoneRepository
{
    public TransferZoneRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
    {
    }

    public async Task<TransferZoneDto> Detail(Guid Id)
    {
        var data = FindByCondition(x => x.Id == Id, true).Include(x => x.City).Include(x => x.PlaceList)
            .Select(x => new TransferZoneDto()
            {
                Id = x.Id,
                CityId = x.CityId,
                CityName = x.City.CityName,
                Name = x.Name,
                TimeOffset = x.TimeOffset,
                IsActive = x.IsActive,
                Places = x.PlaceList.Where(x=> !x.IsDeleted).Select(x => x.TransferPlaceId).ToList()
            }).FirstOrDefault();
        return data;
    }

    public async Task<TransferZonePaginationDto> GetList(TransferZoneListQuery model)
    {
        var data = new TransferZonePaginationDto(model.PaginationSetting);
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
                   "tp.Id, tp.Name, tp.TimeOffset, tp.CityId, tp.IsActive, ct.CityName",
            };
            query.Table = "Transfer.Zone tp";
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
                data.DataList = ds.Read<TransferZoneDto>().ToList();
                data.PaginationSetting.TotalRows = ds.Read<int>().Single();
            }
            return data;
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<List<ParentDropdownModel>> GetFromDropdown(string? Keyword)
    {
        var prms = CreateDynamicParameters();
        QueryBuilder query = new QueryBuilder();
        query.Columns = new string[]
        {
            "Distinct placeFrom.Id, placeFrom.Name",
        };
        query.Table = "Transfer.DetailZone tdzFrom";
        query.JoinCluses.Add(new QueryJoinClause()
        {
            JoinMethod = JoinOptions.InnerJoin,
            Subject = $"Transfer.Zone zoneFrom",
            Criteria = "tdzFrom.TransferZoneId = zoneFrom.Id AND zoneFrom.IsDeleted = 0 AND tdzFrom.IsFromZone = 1"
        });
        query.JoinCluses.Add(new QueryJoinClause()
        {
            JoinMethod = JoinOptions.InnerJoin,
            Subject = $"Transfer.ZonePlace zpFrom",
            Criteria = "zoneFrom.Id = zpFrom.TransferZoneId AND zpFrom.IsDeleted = 0"
        });
        query.JoinCluses.Add(new QueryJoinClause()
        {
            JoinMethod = JoinOptions.InnerJoin,
            Subject = $"Transfer.Place placeFrom",
            Criteria = "zpFrom.TransferPlaceId = placeFrom.Id AND placeFrom.IsDeleted = 0"
        });
        query.Conditions.Add(new QueryCondition()
        {
            Operation = Logic.AND,
            Condition = $"tdzFrom.IsDeleted =0"
        });
        if (!string.IsNullOrWhiteSpace(Keyword))
        {
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "(placeFrom.Name Like @Keyword)"
            });
            prms.Add("Keyword", "%" + Keyword + "%");
        }

        StringBuilder sql = new StringBuilder();
        sql.AppendLine(query.BuildQuery());
        using (var connection = CreateConnection())
        {
            var ds = await connection.QueryMultipleAsync(sql.ToString(), prms, commandType: CommandType.Text);
            return ds.Read<ParentDropdownModel>().ToList();
        }
    }

    public async Task<List<ParentDropdownModel>> GetToDropdown(Guid Id, string? Keyword)
    {
        var prms = CreateDynamicParameters();
        QueryBuilder query = new QueryBuilder();
        query.Columns = new string[]
        {
            "Distinct placeTo.Id, placeTo.Name",
        };
        query.Table = "Transfer.ZonePlace zpFrom";
        query.JoinCluses.Add(new QueryJoinClause()
        {
            JoinMethod = JoinOptions.InnerJoin,
            Subject = $"Transfer.Zone zoneFrom",
            Criteria = "zpFrom.TransferZoneId = zoneFrom.Id AND zoneFrom.IsDeleted = 0 AND zpFrom.IsDeleted = 0"
        });
        query.JoinCluses.Add(new QueryJoinClause()
        {
            JoinMethod = JoinOptions.InnerJoin,
            Subject = $"Transfer.DetailZone tdzFrom",
            Criteria = "zoneFrom.Id = tdzFrom.TransferZoneId AND tdzFrom.IsFromZone = 1 AND tdzFrom.IsDeleted = 0"
        });
        query.JoinCluses.Add(new QueryJoinClause()
        {
            JoinMethod = JoinOptions.InnerJoin,
            Subject = $"Transfer.DetailZone tdzTo",
            Criteria = "tdzFrom.TransferDetailId = tdzTo.TransferDetailId AND tdzTo.IsFromZone = 0   AND tdzTo.IsDeleted = 0"
        });
        query.JoinCluses.Add(new QueryJoinClause()
        {
            JoinMethod = JoinOptions.InnerJoin,
            Subject = $"Transfer.Zone zoneTo",
            Criteria = "tdzTo.TransferZoneId = zoneTo.Id AND zoneTo.IsDeleted = 0"
        });
        query.JoinCluses.Add(new QueryJoinClause()
        {
            JoinMethod = JoinOptions.InnerJoin,
            Subject = $"Transfer.ZonePlace zpTo",
            Criteria = "zoneTo.Id = zpTo.TransferZoneId AND zpTo.IsDeleted = 0"
        });
        query.JoinCluses.Add(new QueryJoinClause()
        {
            JoinMethod = JoinOptions.InnerJoin,
            Subject = $"Transfer.Place placeTo",
            Criteria = "zpTo.TransferPlaceId = placeTo.Id AND placeTo.IsDeleted = 0"
        });
        query.Conditions.Add(new QueryCondition()
        {
            Operation = Logic.AND,
            Condition = $"zpFrom.TransferPlaceId = '{Id}'"
        });
        if (!string.IsNullOrWhiteSpace(Keyword))
        {
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "(placeTo.Name Like @Keyword)"
            });
            prms.Add("Keyword", "%" + Keyword + "%");
        }

        StringBuilder sql = new StringBuilder();
        sql.AppendLine(query.BuildQuery());
        using (var connection = CreateConnection())
        {
            var ds = await connection.QueryMultipleAsync(sql.ToString(), prms, commandType: CommandType.Text);
            return ds.Read<ParentDropdownModel>().ToList();
        }
    }
}
