using Dapper;
using hotelBooking.Application.Contracts.Persistence.Master;
using hotelBooking.Application.Features.Master.Command.DeleteMasterAmenities;
using hotelBooking.Application.Features.Master.Command.DeleteMealType;
using hotelBooking.Application.Features.Master.Queries.GetMasterAmenitiesList.Dto;
using hotelBooking.Application.Features.Master.Queries.GetMasterAmenitiesList;
using hotelBooking.Application.Features.Master.Queries.GetMealTypeDetail;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;
using hotelBooking.Application.Features.Master.Queries.GetMealTypeList.Dto;
using hotelBooking.Application.Features.Master.Queries.GetMealTypeList;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Application.Features.Master.Queries.GetMealTypeDropdown;

namespace hotelBooking.Infrastructure.Repositories.Master
{
    public class MealTypeRepository : RepositoryBase<MealType>, IMealTypeRepository
    {
        public MealTypeRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
        }

        public async Task<int> Delete(DeleteMealTypeCommand model)
        {
            try
            {
                string _selectQuery = "Update Master.MealType set IsDeleted=1 Where Id = @MealTypeId";
                var parameters = new DynamicParameters();
                parameters.Add("MealTypeId", model.Id, DbType.Guid);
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

        public async Task<MealTypeDto> GetDetail(GetMealTypeDetailQuery model)
        {
            try
            {
                string _selectQuery = "SELECT * FROM Master.MealType Where Id = @mealTypeId";
                var parameters = new DynamicParameters();
                parameters.Add("mealTypeId", model.Id, DbType.Guid);
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryFirstAsync<MealTypeDto>(_selectQuery, parameters));
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<MealTypePaginationDto> GetListAsync(GetMealTypeListQuery model)
        {
            var data = new MealTypePaginationDto(model.PaginationSetting);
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
                query.Table = "Master.MealType";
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
                    data.MealList = ds.Read<MealTypeDto>().ToList();
                    data.PaginationSetting.TotalRows = ds.Read<int>().Single();
                }
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<ParentDropdownModel>> GetDropdown(GetMealTypeDropDownQuery request)
        {
            try
            {
                QueryBuilder query = new();
                var parameters = CreateDynamicParameters();
                query.Columns = new[]
                {
                "mt.Id,mt.Name as Name"
                };
                query.Table = " Master.MealType mt ";
               
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "mt.IsActive= 1"
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "mt.IsDeleted =0;"
                });

                StringBuilder sql = new StringBuilder();
                sql.AppendLine(query.BuildQuery());
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryAsync<ParentDropdownModel>(sql.ToString(), parameters)).ToList();

                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

    }
}
