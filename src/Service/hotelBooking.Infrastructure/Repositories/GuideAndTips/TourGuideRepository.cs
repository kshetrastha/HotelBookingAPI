using Dapper;
using hotelBooking.Application.Contracts.Persistence.GuideAndTips;
using hotelBooking.Application.Features.GuideAndTips.Queries.GetPaginatedTour;
using hotelBooking.Application.Features.GuideAndTips.Queries.GetPaginatedTour.Dto;
using hotelBooking.Application.Features.GuideAndTips.Queries.GetTourById;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Domain.Entities.GuideAndTips.DatabaseModel;
using hotelBooking.Domain.Entities.GuideAndTips.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.GuideAndTips
{
    public class TourGuideRepository : RepositoryBase<TourGuide>, ITourGuideRepository
    {
        public TourGuideRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
        }

        public async Task<TourGuideDto> GetDetail(GetTourByIdQuery request)
        {
            TourGuideDto data = new();
            QueryBuilder query = new QueryBuilder();
            query.Columns = new string[]
            {
                " tg.Id,tg.Title ,tg.Description ,tg.Content ,tg.Id as TourId,tg.CreatedDate as CreatedDate,fm.Id as FileMappingId, fd.ContentType,fd.FileURL,fd.OriginalName, 'TourPhoto' as PhotoCategory"

            };
            query.Table = "Tour.Guide tg";

            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = "Media.FileMapping fm",
                Criteria = "fm.TargetID = tg.Id"
            });
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = "Media.FileDetail fd",
                Criteria = "fm.FileDetailId = fd.Id"
            });
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "(fm.IsDeleted = 0)"
            });
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"(tg.Id='{request.Id}')"
            });

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(query.BuildQuery());

            using (var connection = CreateConnection())
            {
                var lookup = new Dictionary<Guid, TourGuideDto>();
                var dataList = (await connection.QueryAsync<TourGuideDto, ImageSearchDto, TourGuideDto>(
                    sql.ToString(), (tour, images) =>
                    {
                        if (!lookup.TryGetValue(tour.Id, out var tourGuide))
                        {
                            lookup.Add(tour.Id, tour);
                            tour.Content = tour.Content.Replace("{CurrentOriginBaseURL}", request.Origin);
                            tourGuide = tour;
                            tour.ImageList = new List<ImageSearchDto>();
                        }
                        if (images != null)
                        {
                            tourGuide.ImageList.Add(images);
                        }
                        return tourGuide;
                    }, splitOn: "ContentType")).Distinct().ToList();
                data = dataList.FirstOrDefault();

            }
            foreach (var item in data.ImageList)
            {
                item.FileURL = request.Origin + '/' + item.FileURL;
            }
            return data;
        }

        public async Task<TourPaginationModel> GetList(GetPaginatedTourQuery model)
        {
            var data = new TourPaginationModel(model.PaginationSetting);
            try
            {
                var ord = model.PaginationSetting.OrderBy;
                if (string.IsNullOrWhiteSpace(model.PaginationSetting.OrderBy))
                    ord = "tg.CreatedDate";
                var prms = CreateDynamicParameters();
                QueryBuilder query = new QueryBuilder();
                query.Columns = new string[]
                {
                    "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (model.PaginationSetting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
                   "tg.Id,tg.Title,tg.Description,tg.Content,tg.IsActive,tg.IsDeleted,tg.CreatedDate",
                   "fd.FileUrl,fd.OriginalName"
                };
                query.Table = "Tour.Guide tg ";

                query.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.LeftJoin,
                    Subject = "Media.FileMapping fm ",
                    Criteria = "fm.TargetID = tg.Id "
                });
                query.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.LeftJoin,
                    Subject = "Media.FileDetail fd ",
                    Criteria = "fm.FileDetailId = fd.Id "
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(fm.IsDeleted = 0)"
                });
                if (!string.IsNullOrWhiteSpace(model.Keyword))
                {
                    query.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.AND,
                        Condition = "(Title Like @Keyword)"
                    });
                    prms.Add("Keyword", "%" + model.Keyword + "%");
                }
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(tg.IsDeleted=0)"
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
                    data.DataList = ds.Read<TourPaginationDto>().ToList();
                    data.PaginationSetting.TotalRows = ds.Read<int>().Single();
                }
                foreach (var item in data.DataList)
                {
                    item.FileUrl = model.Origin + '/' + item.FileUrl;
                }
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
