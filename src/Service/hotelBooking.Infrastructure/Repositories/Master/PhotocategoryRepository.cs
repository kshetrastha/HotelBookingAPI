using Dapper;
using hotelBooking.Application.Contracts.Persistence.Master;
using hotelBooking.Application.Features.Master.Command.DeletePhotoCategory;
using hotelBooking.Application.Features.Master.Queries.GetAllPhotoCategory;
using hotelBooking.Application.Features.Master.Queries.GetAllPhotoCategory.Model;
using hotelBooking.Application.Features.Master.Queries.GetPhotoCategoryDetail;
using hotelBooking.Application.Features.Master.Queries.GetPhotoCategoryList;
using hotelBooking.Application.Features.Master.Queries.GetPhotoCategoryList.Dto;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.Master
{
    public class PhotocategoryRepository : RepositoryBase<PhotoCategory>, IPhotocategoryRepository
    {
        public PhotocategoryRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
        }

        public async Task<int> Delete(DeletePhotoCategoryCommand command)
        {
            try
            {
                string _selectQuery = "Update Master.PhotoCategory set IsDeleted= 1 Where Id = @PhotoCategoryId";
                var parameters = new DynamicParameters();
                parameters.Add("PhotoCategoryId", command.Id, DbType.Guid);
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

        public async Task<List<BaiscPhotoCategoryDto>> GetAllAsync(GetAllPhotoCategoryQuery model)
        {
            try
            {
                string _selectQuery = "SELECT Id,Name FROM Master.PhotoCategory Where IsDeleted = 0 and IsActive =1";
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryAsync<BaiscPhotoCategoryDto>(_selectQuery)).ToList();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<PhotoCategoryDto> GetDetails(GetPhotoCategoryDetailQuery query)
        {
            try
            {
                string _selectQuery = "SELECT * FROM Master.PhotoCategory Where Id = @PhotoCategoryId";
                var parameters = new DynamicParameters();
                parameters.Add("PhotoCategoryId", query.Id, DbType.Guid);
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryFirstAsync<PhotoCategoryDto>(_selectQuery, parameters));
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<PhotoCategoryPaginationDto> GetListAsync(GetPhotoCategoryListQuery model)
        {
            var data = new PhotoCategoryPaginationDto(model.PaginationSetting);
            try
            {
                var ord = model.PaginationSetting.OrderBy;
                if (string.IsNullOrWhiteSpace(model.PaginationSetting.OrderBy))
                    ord = "Id";
                var prms = CreateDynamicParameters();
                QueryBuilder query = new QueryBuilder();
                query.Columns = new string[]
                {
                    "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (model.PaginationSetting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
                   "*",
                };
                query.Table = "Master.PhotoCategory";
                if (!string.IsNullOrWhiteSpace(model.Keyword))
                {
                    query.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.AND,
                        Condition = "(Name Like @Keyword)"
                    });
                    prms.Add("Keyword", "%" + model.Keyword + "%");
                }
                if (model.ActiveStatus > 0)
                {
                    var statusCheck = model.ActiveStatus == 1 ? "1" : "0";
                    query.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.AND,
                        Condition = $"(IsActive={statusCheck})"
                    });
                }
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(IsDeleted=0)"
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
                    data.PhotoCategoryList = ds.Read<PhotoCategoryDto>().ToList();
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
}
