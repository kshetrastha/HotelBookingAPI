using Dapper;
using hotelBooking.Application.Contracts.Persistence.Hotel;
using hotelBooking.Application.Exceptions;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelList.Dto;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelList;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;
using System.Data;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using System.Text;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown;
using hotelBooking.Application.Features.Hotel.Command.DeleteHotelStories;
using hotelBooking.Application.Features.Hotel.Command.DeleteHotelDetail;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelFileList;
using hotelBooking.Application.Features.Hotel.Command.DeleteHotelFile;
using Microsoft.AspNetCore.Http;
using hotelBooking.Shared.Extensions;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelSubChainDropDown;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelDropdown;

namespace hotelBooking.Infrastructure.Repositories.Hotel
{
    public class HotelDetailRepository : RepositoryBase<HotelDetails>, IHotelDetailRepository
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        string _selectQuery = "SELECT * FROM Hotel.HotelDetails";

        public HotelDetailRepository(IConfiguration configuration, RepositoryContext repositoryContext, IHttpContextAccessor httpContextAccessor) : base(configuration, repositoryContext)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<HotelPaginationModel> GetAll(GetHotelListQuery model)
        {
            var userHotels = _httpContextAccessor.HttpContext.User.AssignedHotels()?.Where(a=>!string.IsNullOrEmpty(a)).ToList();
            var data = new HotelPaginationModel(model.PaginationSetting);
            try
            {
                var ord = model.PaginationSetting.OrderBy;
                if (string.IsNullOrWhiteSpace(model.PaginationSetting.OrderBy))
                    ord = "child.Id";
                var prms = CreateDynamicParameters();
                QueryBuilder query = new QueryBuilder();
                query.Columns = new string[]
                {
                    "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (model.PaginationSetting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
                   "child.Id, child.Name, child.EstablishedYear, child.IsActive,parent.Id as HotelChainId, parent.Name as HotelChainName"
                };
                query.Table = "Hotel.HotelDetails child";

                query.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.LeftJoin,
                    Subject = "Master.HotelChain parent",
                    Criteria = "child.HotelChainId = parent.Id"
                });

                if (!string.IsNullOrWhiteSpace(model.Keyword))
                {
                    query.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.AND,
                        Condition = "(child.Name Like @Keyword)"
                    });
                    prms.Add("Keyword", "%" + model.Keyword + "%");
                }
                if (model.IsParent)
                {
                    query.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.AND,
                        Condition = "(child.Id is null)"
                    });
                }
                if (model.ActiveStatus > 0)
                {
                    var statusCheck = model.ActiveStatus == 1 ? "1" : "0";
                    query.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.AND,
                        Condition = $"(child.IsActive={statusCheck})"
                    });
                }
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(child.IsDeleted=0 AND (parent.IsDeleted = 0 OR parent.Id IS NULL))"
                });
                if (!_httpContextAccessor.HttpContext.User.IsSuperAdmin())
                {
                    if (userHotels != null )
                    {
                        query.Conditions.Add(new QueryCondition()
                        {
                            Operation = Logic.AND,
                            Condition = $"(child.Id IN @ids)"
                        });
                        prms.Add("ids", userHotels);
                    }
                }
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
                    data.HotelList = ds.Read<HotelDetailDto>().ToList();
                    data.PaginationSetting.TotalRows = ds.Read<int>().Single();
                }
                return data;
            }
            catch (Exception wx)
            {
                throw;
            }
        }

        public async Task<DetailHotelModel> GetHotelDetailByIdAsync(Guid id)
        {
            try
            {
                _selectQuery = _selectQuery + " Where Id = @HotelId";
                var parameters = new DynamicParameters();
                parameters.Add("HotelId", id, DbType.Guid);
                using var connection = CreateConnection();
                return (await connection.QueryFirstAsync<DetailHotelModel>(_selectQuery, parameters));

            }
            catch (Exception ex)
            {
                throw new NotFoundException(ex.Message);
            }
        }

        public async Task<List<ParentDropdownModelWithSelection>> GetDropdown(GetParentHotelDropDownQuery model)
        {
            try
            {
                string query = $"SELECT Top 10 Id,Name,IsIndependent as IsSelected FROM Master.HotelChain Where Name like ('%{model.Keyword}%') AND IsDeleted=0 and IsActive=1";
                using var connection = CreateConnection();
                var ds = await connection.QueryMultipleAsync(query, commandType: CommandType.Text);
                return ds.Read<ParentDropdownModelWithSelection>().ToList();
            }
            catch (Exception ex)
            {
                throw new NotFoundException(ex.Message);
            }
        }

        public async Task<int> Delete(DeleteHotelStoriesCommand model)
        {
            try
            {
                string _selectQuery = "Update Hotel.HotelStories set IsDeleted= 1 Where Id = @StoriesId";
                var parameters = new DynamicParameters();
                parameters.Add("StoriesId", model.Id, DbType.Guid);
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

        public async Task<int> Delete(DeleteHotelDetailCommand model)
        {
            try
            {
                string _selectQuery = "Update Hotel.HotelDetails set IsDeleted= 1 Where Id = @HotelId";
                var parameters = new DynamicParameters();
                parameters.Add("HotelId", model.Id, DbType.Guid);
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

        public async Task<List<HotelFileDto>> GetAll(GetHotelFileListQuery model)
        {
            try
            {
                QueryBuilder _query = new QueryBuilder();
                var _queryParameters = CreateDynamicParameters();
                _query.Columns = new string[]{
                    "mfm.Id,mfd.OriginalName,mfd.ContentType,mfd.FileName,mfm.TargetId as HotelDetailsId,mfm.FileCategoryId as PhotoCategoryId,CONCAT(@OriginURL,FileURL) as FileURL "
                };
                _query.Table = "Media.FileMapping mfm ";
                _query.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.InnerJoin,
                    Subject = $"Media.FileDetail mfd ",
                    Criteria = "mfd.Id = mfm.FileDetailId "
                });
                _query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "mfm.TargetId = @HotelDetailId"
                });
                _query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "mfm.FileCategoryId = @FileCategoryId"
                });
                _query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "mfm.IsDeleted=0"
                });

                _queryParameters.Add("HotelDetailId", model.HotelDetailId, DbType.Guid);
                _queryParameters.Add("FileCategoryId", model.PhotoCategoryId, DbType.Guid);
                _queryParameters.Add("OriginURL", model.Origin, DbType.String);
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(_query.BuildQuery());
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryAsync<HotelFileDto>(sql.ToString(), _queryParameters)).ToList();
                }

            }
            catch (Exception ex)
            {
                throw new NotFoundException(ex.Message);
            }
        }

        public async Task<int> Delete(DeleteHotelFileCommand model)
        {
            try
            {
                string _selectQuery = "Update Media.FileMapping set IsDeleted= 1 Where Id in @FileMappingId";
                var parameters = new DynamicParameters();
                parameters.Add("FileMappingId", model.Id.ToArray());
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

        public async Task<List<ParentDropdownModel>> GetDropdown(GetHotelSubChainDropDownQuery model)
        {
            try
            {
                string query = $"SELECT Top 10 * FROM Master.HotelSubChain Where Name like ('%{model.Keyword}%') AND IsDeleted=0 and IsActive=1";
                using var connection = CreateConnection();
                var ds = await connection.QueryMultipleAsync(query, commandType: CommandType.Text);
                return ds.Read<ParentDropdownModel>().ToList();
            }
            catch (Exception ex)
            {
                throw new NotFoundException(ex.Message);
            }
        }

        public async Task<List<ParentDropdownModel>> GetDropdown(GetHotelDropdownQuery model)
        {
            try
            {
                string query = $"SELECT Id,Name FROM Hotel.HotelDetails Where Name like ('%{model.Keyword}%') AND IsDeleted=0 and IsActive=1";
                using var connection = CreateConnection();
                var ds = await connection.QueryMultipleAsync(query, commandType: CommandType.Text);
                return ds.Read<ParentDropdownModel>().ToList();
            }
            catch (Exception ex)
            {
                throw new NotFoundException(ex.Message);
            }
        }
    }
}
