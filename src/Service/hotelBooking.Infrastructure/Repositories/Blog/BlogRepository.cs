using Dapper;
using hotelBooking.Application.Contracts.Persistence.Blog;
using hotelBooking.Application.Features.Blog.Queries.BlogDetail;
using hotelBooking.Application.Features.Blog.Queries.GetPaginatedBlog;
using hotelBooking.Application.Features.Blog.Queries.GetPaginatedBlog.Dto;
using hotelBooking.Application.Features.Blog.Queries.GetPopularBlog;
using hotelBooking.Domain.Entities.Blog.DatabaseModel;
using hotelBooking.Domain.Entities.Blog.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.Blog
{
    public class BlogRepository : RepositoryBase<BlogDetail>, IBlogRepository
    {
        private readonly IConfiguration _configuration;
        private readonly RepositoryContext _repositoryContext;

        public BlogRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
            _configuration = configuration;
            _repositoryContext = repositoryContext;
        }

        public async Task<BlogDetailWithImageDto> GetDetail(BlogDetailQuery request)
        {
            BlogDetailWithImageDto data = new();
            QueryBuilder query = new QueryBuilder();
            var prms = CreateDynamicParameters();
            query.Columns = new string[]
            {
                "bd.Id, bd.Title, bd.Category, bd.Description, bd.Content, bd.IsActive, bd.IsDeleted, bd.CreatedDate, fm.Id as FileMappingId, fd.ContentType, CONCAT(@OriginURL,fd.FileUrl) as FileURL, " +
                "fd.OriginalName, 'TourPhoto' as PhotoCategory"
            };
            query.Table = "Blog.Detail bd";

            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = "Media.FileMapping fm",
                Criteria = "fm.TargetID = bd.Id"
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
                Condition = $"(bd.Id='{request.Id}')"
            });

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(query.BuildQuery());
            prms.Add("OriginURL", request.Origin + "/", DbType.String);

            using (var connection = CreateConnection())
            {
                var lookup = new Dictionary<Guid, BlogDetailWithImageDto>();
                var dataList = (await connection.QueryAsync<BlogDetailWithImageDto, BlogImageSearchDto, BlogDetailWithImageDto>(
                    sql.ToString(), (tour, images) =>
                    {
                        if (!lookup.TryGetValue(tour.Id, out var tourGuide))
                        {
                            lookup.Add(tour.Id, tour);
                            tour.Content = tour.Content.Replace("{CurrentOriginBaseURL}", request.Origin);
                            tourGuide = tour;
                            tour.ImageList = new List<BlogImageSearchDto>();
                        }
                        if (images != null)
                        {
                            tourGuide.ImageList.Add(images);
                        }
                        return tourGuide;
                    }, splitOn: "FileMappingId", param: prms)).Distinct().ToList();
                data = dataList.FirstOrDefault();
            }
            return data;
        }

        public async Task<BlogPaginationModel> GetList(GetPaginatedBlogQuery model)
        {
            var data = new BlogPaginationModel(model.PaginationSetting);
            try
            {
                var ord = model.PaginationSetting.OrderBy;
                if (string.IsNullOrWhiteSpace(model.PaginationSetting.OrderBy))
                    ord = "bd.CreatedDate";
                var prms = CreateDynamicParameters();
                QueryBuilder query = new QueryBuilder();
                query.Columns = new string[]
                {
                    "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (model.PaginationSetting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
                   "bd.Id, bd.Title, bd.TotalView, bd.Category, bd.Description, bd.Content, bd.IsActive, bd.IsDeleted, bd.CreatedDate",
                   "CONCAT(@OriginURL,fd.FileUrl) as FileURL ,fd.OriginalName"
                };
                query.Table = "Blog.Detail bd ";

                query.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.LeftJoin,
                    Subject = "Media.FileMapping fm ",
                    Criteria = "fm.TargetID = bd.Id "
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
                if (model.Category != null && model.Category > 0)
                {
                    query.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.AND,
                        Condition = $"(bd.Category = {model.Category})"
                    });
                }
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(bd.IsDeleted=0)"
                });

                StringBuilder sql = new StringBuilder();
                sql.AppendLine(";WITH PAGED AS (");
                sql.AppendLine(query.BuildQuery());
                sql.AppendLine(")");
                sql.AppendLine("SELECT * FROM PAGED WHERE SNO BETWEEN @start_row AND @end_row;");
                sql.AppendLine(query.BuildCountQuery());
                prms.Add("OriginURL", model.Origin + "/", DbType.String);
                prms.Add("start_row", (model.PaginationSetting.PageNum - 1) * model.PaginationSetting.PageSize + 1);
                prms.Add("end_row", model.PaginationSetting.PageNum * model.PaginationSetting.PageSize);

                using (var connection = CreateConnection())
                {
                    var ds = await connection.QueryMultipleAsync(sql.ToString(), prms, commandType: CommandType.Text);
                    data.DataList = ds.Read<BlogDetailDto>().ToList();
                    data.PaginationSetting.TotalRows = ds.Read<int>().Single();
                }
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Guid> CreateUpdate(BlogDetail model)
        {
            if (model.Id == new Guid())
                Create(model);
            else
            {
                var data = FindById(model.Id);
                data.Category = model.Category;
                data.Title = model.Title;
                data.Description = model.Description;
                Update(data);
            }
            await _repositoryContext.SaveChangesAsync();
            return model.Id;
        }

        public async Task<List<BlogDetailDto>> GetMostViewed(GetPopularBlogQuery model)
        {
            List<BlogDetailDto> data = new();
            try
            {
                var prms = CreateDynamicParameters();
                QueryBuilder query = new QueryBuilder();
                query.Columns = new string[]
                {
                    "ROW_NUMBER() OVER (ORDER BY bd.TotalView DESC) AS SNO",
                   "bd.Id, bd.Title, bd.TotalView ,bd.Category, bd.Description, bd.Content, bd.IsActive, bd.IsDeleted, bd.CreatedDate",
                   "CONCAT(@OriginURL,fd.FileUrl) as FileURL ,fd.OriginalName"
                };
                query.Table = "Blog.Detail bd ";

                query.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.LeftJoin,
                    Subject = "Media.FileMapping fm ",
                    Criteria = "fm.TargetID = bd.Id "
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
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(bd.IsDeleted=0)"
                });

                StringBuilder sql = new StringBuilder();
                sql.AppendLine(";WITH PAGED AS (");
                sql.AppendLine(query.BuildQuery());
                sql.AppendLine(")");
                sql.AppendLine("SELECT * FROM PAGED WHERE SNO BETWEEN @start_row AND @end_row;");
                prms.Add("OriginURL", model.Origin + "/", DbType.String);
                prms.Add("start_row", 1);
                prms.Add("end_row", 2);

                using (var connection = CreateConnection())
                {
                    var ds = await connection.QueryMultipleAsync(sql.ToString(), prms, commandType: CommandType.Text);
                    data = ds.Read<BlogDetailDto>().ToList();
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
