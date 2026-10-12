using Dapper;
using hotelBooking.Application.Contracts.Persistence.Package;
using hotelBooking.Application.Features.Package.Queries.ClientStaticPackageDetail;
using hotelBooking.Application.Features.Package.Queries.ClientStaticPackageList;
using hotelBooking.Application.Features.Package.Queries.DestinationDropdown;
using hotelBooking.Application.Features.Package.Queries.StaticPackageList;
using hotelBooking.Application.Features.Package.Queries.StaticPackageList.Dto;
using hotelBooking.Domain.Entities.Package.DatabaseModel;
using hotelBooking.Domain.Entities.Package.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.Package;
public class StaticPackageRepository : RepositoryBase<StaticDetail>, IStaticPackageRepository
{
    private readonly RepositoryContext _db;

    public StaticPackageRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
    {
        _db = repositoryContext;
    }

    public async Task<StaticPackageDto> Detail(Guid Id)
    {
        var data = await FindByCondition(x => x.Id == Id, false).Include(x => x.Country).Include(x => x.Destination).ThenInclude(x => x.City).Select(x => new StaticPackageDto()
        {
            Id = Id,
            Name = x.Name,
            Code = x.Code,
            CountryId = x.CountryId,
            CountryName = x.Country.CountryName,
            Days = x.Days,
            Night = x.Night,
            StartDate = x.StartDate,
            EndDate = x.EndDate,
            SaleStartDate = x.SaleStartDate,
            SaleEndDate = x.SaleEndDate,
            TravelStart = x.TravelStart,
            TravelEnd = x.TravelEnd,
            MaxAdt = x.MaxAdt,
            MinAdt = x.MinAdt,
            MaxChld = x.MaxChld,
            MinChld = x.MinChld,
            Description = x.Description,
            Exclustion = x.Exclustion,
            Inclusion = x.Inclusion,
            Highlight = x.Highlight,
            ImportantNote = x.ImportantNote,
            OperationDays = x.OperationDays,
            TermsAndCondition = x.TermsAndCondition,
            IsActive = x.IsActive,
            Destination = x.Destination.Where(x => x.IsActive && !x.IsDeleted).Select(d => new DestinationCreateUpdateModel()
            {
                Id = d.Id,
                CityId = d.CityId,
                StaticDetailId = d.StaticDetailId,
                CityName = d.City.CityName
            }).ToList()
        }).FirstOrDefaultAsync();
        return data;
    }

    public async Task<List<DestinationDropdownModel>> GetDestination(DestinationDropdownQuery request)
    {
        var data = from ct in _db.City
                   join dest in _db.PackageDestination on ct.Id equals dest.CityId into destCTJOIN
                   from destCt in destCTJOIN.DefaultIfEmpty()
                   where ct.CityName.Contains(request.Keyword)
                   select new DestinationDropdownModel()
                   {
                       Id = destCt.Id,
                       CityId = ct.Id,
                       StaticDetailId = destCt.StaticDetailId
                   };
        return data.ToList();
    }

    public async Task<StaticPackagePaginationDto> GetList(StaticPackageListQuery request)
    {
        var data = new StaticPackagePaginationDto(request.PaginationSetting);
        try
        {
            var ord = request.PaginationSetting.OrderBy;
            if (string.IsNullOrWhiteSpace(request.PaginationSetting.OrderBy))
                ord = "psd.Id";
            var prms = CreateDynamicParameters();
            QueryBuilder query = new QueryBuilder();
            query.Columns = new string[]
            {
                    "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (request.PaginationSetting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
                   "psd.Id, psd.Name, psd.Code, psd.Days, psd.Night, psd.StartDate, psd.EndDate, psd.IsActive, ct.CountryName as CountryName",
            };
            query.Table = "Package.StaticDetail psd";
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Region.Country ct",
                Criteria = "psd.CountryId = ct.Id"
            });
            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(psd.Name Like @Keyword)"
                });
                prms.Add("Keyword", "%" + request.Keyword + "%");
            }
            if (request.ActiveStatus > 0)
            {
                var statusCheck = request.ActiveStatus == 1 ? "1" : "0";
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = $"(psd.IsActive={statusCheck})"
                });
            }
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "(psd.IsDeleted=0)"
            });

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(";WITH PAGED AS (");
            sql.AppendLine(query.BuildQuery());
            sql.AppendLine(")");
            sql.AppendLine("SELECT * FROM PAGED WHERE SNO BETWEEN @start_row AND @end_row;");
            sql.AppendLine(query.BuildCountQuery());
            prms.Add("start_row", (request.PaginationSetting.PageNum - 1) * request.PaginationSetting.PageSize + 1);
            prms.Add("end_row", request.PaginationSetting.PageNum * request.PaginationSetting.PageSize);

            using (var connection = CreateConnection())
            {
                var ds = await connection.QueryMultipleAsync(sql.ToString(), prms, commandType: CommandType.Text);
                data.DataList = ds.Read<StaticPackageListDto>().ToList();
                data.PaginationSetting.TotalRows = ds.Read<int>().Single();
            }
            return data;
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<object> GetList(ClientStaticPackageListQuery request)
    {
        var pagesize = request.IsFeatured ? 3 : 6;
        int totalrow = 0;
        List<FeaturedPackageDto> data = new();
        var prms = CreateDynamicParameters();
        QueryBuilder query = new QueryBuilder();
        query.CTES.Add(@"PackageImages AS (
                                SELECT 
                                    fm.TargetId,
                                    fd.FileURL,
                                    fd.ContentType,
                                    ROW_NUMBER() OVER (PARTITION BY fm.TargetId ORDER BY fd.CreatedDate) AS rn
                                FROM 
                                    Media.FileMapping fm
                                JOIN Media.FileDetail fd 
                                    ON fm.FileDetailId = fd.Id
                                WHERE 
                                    fm.IsDeleted = 0 
                                    AND fd.IsDeleted = 0
                            )");

        query.CTES.Add(@"CityAggregated AS (
                                SELECT 
                                    dest.StaticDetailId,
                                    STRING_AGG(ct.CityName, ', ') AS Destination
                                FROM 
                                    Package.Destination dest
                                JOIN Region.City ct 
                                    ON dest.CityId = ct.Id
                                WHERE 
		                            dest.IsActive =1 and dest.IsDeleted =0
                                GROUP BY 
                                    dest.StaticDetailId
                            )");

        query.CTES.Add(@"PackagePrice AS(
		                        SELECT 
			                        sp.StaticDetailId,
			                        sp.Selling,
			                        ROW_NUMBER() OVER (
				                        PARTITION BY sp.StaticDetailId 
				                        ORDER BY 
					                        CASE WHEN sp.Selling IS NULL THEN 1 ELSE 0 END,  -- Non-NULL values first
					                        sp.Selling  -- Then order by Selling value
			                        ) AS rn
		                        FROM 
			                        Package.StaticPrice sp
		                        WHERE 
			                        sp.IsDeleted = 0 
			                        AND sp.Selling > 0
			                        AND sp.IsActive = 1
                        )");

        query.Columns = new string[]
        {
            "ROW_NUMBER() OVER (ORDER BY sd.Id ASC) AS SNO,"+
            "sd.Id,sd.Name,sd.Code,sd.Days,sd.Night,pp.Selling as StartingPrice,sd.Description,co.CountryName, sd.CountryId," +
            "ca.Destination,CONCAT(@OriginURL,img.FileUrl) as FileURL",
        };
        query.Table = "Package.StaticDetail sd";
        query.JoinCluses.Add(new QueryJoinClause()
        {
            JoinMethod = JoinOptions.InnerJoin,
            Subject = $"Region.Country co ",
            Criteria = "sd.CountryId = co.Id"
        });
        query.JoinCluses.Add(new QueryJoinClause()
        {
            JoinMethod = JoinOptions.InnerJoin,
            Subject = $"CityAggregated ca ",
            Criteria = "ca.StaticDetailId = sd.Id"
        });

        query.JoinCluses.Add(new QueryJoinClause()
        {
            JoinMethod = JoinOptions.InnerJoin,
            Subject = $"PackagePrice pp",
            Criteria = "pp.StaticDetailId = sd.Id AND pp.rn = 1"
        });
        query.JoinCluses.Add(new QueryJoinClause()
        {
            JoinMethod = JoinOptions.LeftJoin,
            Subject = $"PackageImages img ",
            Criteria = "img.TargetId = sd.Id AND img.rn = 1"
        });

        if (request.IsRecommendation && request.Destination != null)
        {
            string[] destinations = request.Destination.Split(',', StringSplitOptions.RemoveEmptyEntries);

            if (destinations.Length > 0)
            {
                string condition = string.Join(" OR ", destinations.Select(dest => $"(ca.Destination LIKE '%{dest.Trim()}%')"));

                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = $"({condition})"
                });
            }

            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"(sd.Id <> '{request.Id}')"
            });
        }

        else if (request.Id != null && request.Id != Guid.Empty)
        {
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"(sd.Id = '{request.Id.Value}')"
            });
        }

        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "(sd.Name Like @Keyword)"
            });
            prms.Add("Keyword", "%" + request.Keyword + "%");
        }

        //if (!request.IsFeatured)
        //    query.Conditions.Add(new QueryCondition()
        //    {
        //        Operation = Logic.AND,
        //        Condition = $"(sd.StartDate >= '{request.CheckInDate}' AND sd.EndDate <= '{request.CheckInDate}')"
        //    });

        query.Conditions.Add(new QueryCondition()
        {
            Operation = Logic.AND,
            Condition = $"(sd.IsActive=1)"
        });
        query.Conditions.Add(new QueryCondition()
        {
            Operation = Logic.AND,
            Condition = "(sd.IsDeleted=0)"
        });
        StringBuilder sql = new StringBuilder();
        sql.AppendLine($";WITH {string.Join(",\n", query.CTES.Select(x => x))}");
        sql.AppendLine(",PAGED AS (");
        sql.AppendLine(query.BuildQuery());
        sql.AppendLine(")");
        if (request.IsRecommendation)
            sql.AppendLine("SELECT Top 3 * FROM PAGED WHERE SNO BETWEEN @start_row AND @end_row;");
        else
            sql.AppendLine("SELECT * FROM PAGED WHERE SNO BETWEEN @start_row AND @end_row;");
        sql.AppendLine(query.BuildCountQuery());
        prms.Add("OriginURL", request.Origin + "/", DbType.String);
        prms.Add("start_row", (request.PageNum - 1) == 0 ? 1 : ((request.PageNum - 1) * pagesize) + 1);
        prms.Add("end_row", request.PageNum * pagesize);

        using (var connection = CreateConnection())
        {
            var ds = await connection.QueryMultipleAsync(sql.ToString(), prms, commandType: CommandType.Text);
            data = ds.Read<FeaturedPackageDto>().ToList();
            totalrow = ds.ReadSingle<int>();
        }
        return new { DataList = data, TotalRow = totalrow };
    }

    public async Task<ClientStaticPackageDetailModel> ClientDetail(ClientStaticPackageDetailQuery req)
    {
        var data = await FindByCondition(x => x.Id == req.Id, false)
            .Include(x => x.Country)
            .Include(x => x.PriceList)
            .Include(x => x.PackageItinerary)
            .Include(x => x.ItineraryList).ThenInclude(x => x.FileDetail)
            //.Include(x => x.PackageHotel).ThenInclude(x => x.HotelDetails)
            .Include(x => x.Destination).ThenInclude(x => x.City)
            .Select(x => new ClientStaticPackageDetailModel()
            {
                Id = x.Id,
                Name = x.Name,
                Code = x.Code,
                CountryId = x.CountryId,
                CountryName = x.Country.CountryName,
                Days = x.Days,
                Night = x.Night,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                SaleStartDate = x.SaleStartDate,
                SaleEndDate = x.SaleEndDate,
                TravelStart = x.TravelStart,
                TravelEnd = x.TravelEnd,
                MaxAdt = x.MaxAdt,
                MinAdt = x.MinAdt,
                MaxChld = x.MaxChld,
                MinChld = x.MinChld,
                Description = x.Description,
                Exclustion = x.Exclustion,
                Inclusion = x.Inclusion,
                Highlight = x.Highlight,
                ImportantNote = x.ImportantNote,
                OperationDays = x.OperationDays,
                TermsAndCondition = x.TermsAndCondition,
                Destination = string.Join(",", x.Destination.Select(x => x.City.CityName)),
                PackageItinerary = new ClientPackageItineraryDto()
                {
                    Description = x.PackageItinerary.Description,
                    FileURL = req.Origin + x.PackageItinerary.FileDetail.FileURL
                },
                DayToDyItinerary = x.ItineraryList.Select(x => new ClientDayToDayItineraryDto()
                {
                    Days = x.Days,
                    Info = x.Info,
                    HasBreakfast = x.HasBreakfast,
                    HasDinner = x.HasDinner,
                    HasLunch = x.HasLunch,
                    FileURL = x.FileDetail != null ? req.Origin + x.FileDetail.FileURL : ""
                }).ToList(),
                StartingPrice = x.PriceList.OrderBy(x => x.Selling).FirstOrDefault().Selling ?? 0,
                PriceList = x.PriceList.Select(x => new ClientStaticPriceDto()
                {
                    Cost = x.Cost,
                    IsMarkupPercentage = x.IsMarkupPercentage,
                    Markup = x.Markup,
                    Selling = x.Selling,
                    Type = x.MasterPrice.Name,
                    Order = x.MasterPrice.Order
                }).ToList()
            }).FirstOrDefaultAsync();
        data.HotelList = await HotelList(data.Id, req.Origin);
        return data;
    }

    public async Task<List<PackageHotelDetail>> HotelList(Guid Id, string Origin)
    {
        try
        {
            var prms = CreateDynamicParameters();
            QueryBuilder query = new QueryBuilder();
            query.Columns = new string[]
            {
                $"hd.Id,hd.Name,co.CountryName,hd.Description,hd.Star,ha.City,CONCAT('{Origin}',fd.FileURL) as FileURL",
            };
            query.Table = "Hotel.HotelDetails hd";
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Package.Hotel ph",
                Criteria = "ph.HotelDetailsId = hd.Id AND ph.IsDeleted = 0"
            });
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"(SELECT mfm.TargetId, MIN(fd.Id) AS FileId FROM Media.FileMapping mfm JOIN Media.FileDetail fd ON fd.Id = mfm.FileDetailId GROUP BY mfm.TargetId) firstFile",
                Criteria = "firstFile.TargetId = hd.Id"
            });
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Media.FileDetail fd",
                Criteria = "fd.Id = firstFile.FileId"
            });
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Hotel.HotelAddress ha",
                Criteria = "ha.HotelDetailsId = hd.Id"
            });
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Region.Country co",
                Criteria = "ha.CountryId = co.Id"
            });

            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"ph.StaticDetailId = '{Id}'"
            });

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(query.BuildQuery());
            using (var connection = CreateConnection())
            {
                var ds = await connection.QueryMultipleAsync(sql.ToString(), prms, commandType: CommandType.Text);
                return ds.Read<PackageHotelDetail>().ToList();
            }
        }
        catch (Exception ex)
        {
            throw;
        }
    }
}
