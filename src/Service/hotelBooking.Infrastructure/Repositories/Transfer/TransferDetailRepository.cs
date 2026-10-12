using Dapper;
using hotelBooking.Application.Contracts.Persistence.Transfer;
using hotelBooking.Application.Features.Client.Queries.ClientTransferDetail;
using hotelBooking.Application.Features.Client.Queries.TransferSearch;
using hotelBooking.Application.Features.Client.Queries.TransferSearch.Dto;
using hotelBooking.Application.Features.Package.Queries.ClientStaticPackageDetail;
using hotelBooking.Application.Features.Transfer.Queries.TransferDetailList;
using hotelBooking.Application.Features.Transfer.Queries.TransferDetailList.Dto;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Domain.Entities.PackageMaster.DataTransferObjects;
using hotelBooking.Domain.Entities.Transfer.DatabaseModel;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
using hotelBooking.Domain.Entities.UserDetails.DatabaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Org.BouncyCastle.Crypto;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.Transfer;
public class TransferDetailRepository : RepositoryBase<TransferDetail>, ITransferDetailRepository
{
    private readonly RepositoryContext _repositoryContext;

    public TransferDetailRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
    {
        _repositoryContext = repositoryContext;
    }

    public async Task<TransferDetail> GetById(Guid id)
    {
        return await FindByCondition(x => x.Id == id, true).Include(x => x.VehicleType)
            .Include(x => x.TransferDetailZone).Include(x => x.CityFrom).Include(x => x.CityTo).FirstOrDefaultAsync();
    }

    public async Task<TransferDetailPaginationDto> GetList(TransferDetailListQuery model)
    {
        var data = new TransferDetailPaginationDto(model.PaginationSetting);
        try
        {
            var ord = model.PaginationSetting.OrderBy;
            if (string.IsNullOrWhiteSpace(model.PaginationSetting.OrderBy))
                ord = "td.Id";
            var prms = CreateDynamicParameters();
            QueryBuilder query = new QueryBuilder();
            query.Columns = new string[]
            {
                    "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (model.PaginationSetting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
                   "td.Id, td.Name, td.Code, td.SaleStartDate,td.SaleEndDate,td.TravelStart,td.TravelEnd ,td.IsActive," +
                   "ctFrom.CityName as CityFromName, ctTo.CityName as CityToName",
            };
            query.Table = "Transfer.Detail td";
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Region.City ctFrom",
                Criteria = "ctFrom.Id = td.CityFromId"
            });
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Region.City ctTo",
                Criteria = "ctTo.Id = td.CityToId"
            });

            if (!string.IsNullOrWhiteSpace(model.Keyword))
            {
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(td.Name Like @Keyword)"
                });
                prms.Add("Keyword", "%" + model.Keyword + "%");
            }
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "(td.IsDeleted=0)"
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
                data.DataList = ds.Read<TransferDetalListDto>().ToList();
                data.PaginationSetting.TotalRows = ds.Read<int>().Single();
            }
            return data;
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<List<Guid>> Search(ClientTransferSearchQuery model)
    {
        try
        {
            var prms = CreateDynamicParameters();
            QueryBuilder query = new QueryBuilder();
            query.Columns = new string[]
            {
                   "Distinct td.Id"
            };
            query.Table = "Transfer.Detail td";
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Transfer.DetailZone tdzFrom",
                Criteria = "td.Id = tdzFrom.TransferDetailId AND tdzFrom.IsFromZone = 1 AND tdzFrom.IsDeleted = 0"
            });
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Transfer.Zone zoneFrom",
                Criteria = "tdzFrom.TransferZoneId = zoneFrom.Id AND zoneFrom.IsDeleted = 0"
            });
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Transfer.DetailZone tdzTo",
                Criteria = "td.Id = tdzTo.TransferDetailId AND tdzTo.IsFromZone = 0 AND tdzTo.IsDeleted = 0"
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
                Subject = $"Transfer.ZonePlace zpFrom",
                Criteria = "zoneFrom.Id = zpFrom.TransferZoneId AND zpFrom.IsDeleted = 0"
            });
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Transfer.Place placeFrom",
                Criteria = "zpFrom.TransferPlaceId = placeFrom.Id AND placeFrom.IsDeleted = 0"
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
                Condition = $"(GETDATE()>=td.SaleStartDate AND GETDATE()<=td.SaleEndDate)"
            });
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"(placeFrom.Id ='{model.From}' AND placeTo.Id='{model.To}')"
            });
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"('{model.CheckInDate}' >= td.TravelStart AND '{model.CheckInDate}' <= td.TravelEnd)"
            });
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"{model.Adult} between td.MinAdt AND td.MaxAdt"
            });
            if (model.Child > 0)
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = $"{model.Child} between td.MinChld AND td.MaxChld"
                });
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "(td.IsDeleted=0)"
            });

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(query.BuildQuery());

            using (var connection = CreateConnection())
            {
                var ids = await connection.QueryAsync<Guid>(sql.ToString(), prms, commandType: CommandType.Text);
                return ids.ToList();
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<TransferSearchPaginationDto> SearchDeail(ClientTransferSearchQuery model, List<Guid> Ids)
    {
        try
        {
            TransferSearchPaginationDto data = new(); ;
            var ord = "tpr.SellingPerAdult";
            var prms = CreateDynamicParameters();
            QueryBuilder query = new QueryBuilder();
            query.Columns = new string[]
            {
                   $"ROW_NUMBER() OVER (ORDER BY {ord} ASC ) AS SNO",
                   $"td.Id, td.Name, td.Code, td.Description, tpr.SellingPerAdult AS PerAdult, tpr.SellingPerChild1 AS PerChild1," +
                   $"tpr.SellingPerChild2 AS PerChild2, CONCAT('{model.Origin}',mfd.FileUrl) as FileUrl",
            };
            query.Table = "Transfer.Detail td";
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Transfer.Price tp",
                Criteria = "td.Id = tp.TransferDetailId"
            });
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Transfer.PriceRange tpr",
                Criteria = "tpr.TransferDetailPriceId = tp.Id"
            });
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $@"(SELECT TOP 1 FileDetailId, TargetId
                            FROM Media.FileMapping
                            WHERE TargetId IN (SELECT Id FROM Transfer.Detail WHERE Id IN @TransferIds)) mfm",
                Criteria = "mfm.TargetId = td.Id"
            });
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $@"Media.FileDetail mfd",
                Criteria = "mfm.FileDetailId = mfd.Id"
            });

            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"{model.Adult} BETWEEN tpr.MinRange AND tpr.MaxRange"
            });
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"tpr.SellingPerAdult IS NOT NULL"
            });
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"td.Id IN @TransferIds"
            });
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(";WITH PAGED AS (");
            sql.AppendLine(query.BuildQuery());
            sql.AppendLine(")");
            sql.AppendLine("SELECT * FROM PAGED WHERE SNO BETWEEN @start_row AND @end_row;");
            sql.AppendLine(query.BuildCountQuery());
            prms.Add("start_row", (model.PageNum - 1) * 10 + 1);
            prms.Add("end_row", model.PageNum * 10);
            prms.Add("TransferIds", Ids);

            using (var connection = CreateConnection())
            {
                var ds = await connection.QueryMultipleAsync(sql.ToString(), prms, commandType: CommandType.Text);
                data.DataList = ds.Read<ClientTransferListModel>().ToList();
                data.TotalRows = ds.Read<int>().Single();
            }
            return data;
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<ClientTransferListModel> SearchDeail(string Origin, Guid Id)
    {
        try
        {
            var prms = CreateDynamicParameters();
            QueryBuilder query = new QueryBuilder();
            query.Columns = new string[]
            {
                   $"TOP 1 td.Id, td.Name, td.Code, td.Description, tpr.SellingPerAdult AS PerAdult, tpr.SellingPerChild1 AS PerChild1," +
                   $"tpr.SellingPerChild2 AS PerChild2, CONCAT('{Origin}',mfd.FileUrl) as FileUrl",
            };
            query.Table = "Transfer.Detail td";
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Transfer.Price tp",
                Criteria = "td.Id = tp.TransferDetailId"
            });
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Transfer.PriceRange tpr",
                Criteria = "tpr.TransferDetailPriceId = tp.Id"
            });
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $@"(SELECT TOP 1 FileDetailId, TargetId
                            FROM Media.FileMapping
                            WHERE TargetId ='{Id}') mfm",
                Criteria = "mfm.TargetId = td.Id"
            });
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $@"Media.FileDetail mfd",
                Criteria = "mfm.FileDetailId = mfd.Id"
            });

            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"tpr.SellingPerAdult IS NOT NULL"
            });
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"td.Id ='{Id}'"
            });
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(query.BuildQuery());

            using (var connection = CreateConnection())
            {
                var ds = await connection.QuerySingleAsync<ClientTransferListModel>(sql.ToString(), prms, commandType: CommandType.Text);
                return ds;
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<List<TransferVehicleTypeDto>> VechicleTypes(Guid Id)
    {
        return await _repositoryContext.TransferVehicleType.Where(x => x.TransferDetailId == Id)
            .Include(x => x.VehicleType).ThenInclude(x => x.PaxRange).Select(x => new TransferVehicleTypeDto()
            {
                Id = x.Id,
                Name = x.VehicleType.Name,
                MinPax = x.VehicleType.MinPax,
                MaxPax = x.VehicleType.MaxPax,
                PaxRange = x.VehicleType.PaxRange.Select(x => new PaxRangeDto()
                {
                    Id = x.Id,
                    Name = x.Name,
                    From = x.From,
                    To = x.To,
                    VehicleTypeId = x.VehicleTypeId
                }).ToList()

            }).ToListAsync();
    }

    public async Task<TransferDetailClientDto> ClientDetail(ClientTransferDetailQuery model)
    {
        try
        {
            TransferSearchPaginationDto data = new(); ;
            var prms = CreateDynamicParameters();
            QueryBuilder query = new QueryBuilder();
            query.Columns = new string[]
            {
                   $"td.Id, td.Name,td.MinAdt,td.MaxAdt,td.MinChld,td.MaxChld, td.Code, td.Description, td.Highlight, td.ImportantNote, td.TermsAndCondition, td.Inclusion, td.Exclusion, tpr.SellingPerAdult AS PerAdult, " +
                   $"tpr.SellingPerChild1 AS PerChild1,tpr.SellingPerChild2 AS PerChild2"
            };
            query.Table = "Transfer.Detail td";
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Transfer.Price tp",
                Criteria = "td.Id = tp.TransferDetailId"
            });
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Transfer.PriceRange tpr",
                Criteria = "tpr.TransferDetailPriceId = tp.Id"
            });
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"{model.Adult} BETWEEN tpr.MinRange AND tpr.MaxRange"
            });
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"tpr.SellingPerAdult IS NOT NULL"
            });
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"td.Id = '{model.Id}'"
            });
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(query.BuildQuery());
            using (var connection = CreateConnection())
            {
                return (await connection.QueryFirstAsync<TransferDetailClientDto>(sql.ToString(), prms));
            }
        }
        catch (Exception)
        {
            throw;
        }
    }
}
