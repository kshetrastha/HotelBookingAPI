using Dapper;
using hotelBooking.Application.Contracts.Persistence.Master;
using hotelBooking.Application.Features.Master.Command.DeleteRestrictionType;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using hotelBooking.Application.Features.Master.Queries.GetRestrictionTypeList.Dto;
using hotelBooking.Application.Features.Master.Queries.GetRestrictionTypeList;
using hotelBooking.Application.Features.Master.Queries.GetRestrictionTypeDetail;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Application.Features.Master.Queries.GetRestrictionTypeDropdown;

namespace hotelBooking.Infrastructure.Repositories.Master
{
    public class RestrictionTypeRepository : RepositoryBase<RestrictionType>, IRestrictionTypeRepository
    {
        public RestrictionTypeRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
        }

        public async Task<int> Delete(DeleteRestrictionTypeCommand model)
        {
            try
            {
                string _selectQuery = "Update Master.RestrictionType set IsDeleted=1 Where Id = @RestrictionTypeId";
                var parameters = new DynamicParameters();
                parameters.Add("RestrictionTypeId", model.Id, DbType.Guid);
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
        public async Task<RestrictionTypePaginationDto> GetListAsync(GetRestrictionTypeListQuery model)
        {
            var data = new RestrictionTypePaginationDto(model.PaginationSetting);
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
                query.Table = "Master.RestrictionType";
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
                    data.RestrictionTypeList = ds.Read<RestrictionTypeDto>().ToList();
                    data.PaginationSetting.TotalRows = ds.Read<int>().Single();
                }
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<RestrictionTypeDto> GetDetail(GetRestrictionTypeDetailQuery model)
        {
            try
            {
                string _selectQuery = "SELECT * FROM Master.RestrictionType Where Id = @restrictionTypeId";
                var parameters = new DynamicParameters();
                parameters.Add("restrictionTypeId", model.Id, DbType.Guid);
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryFirstAsync<RestrictionTypeDto>(_selectQuery, parameters));
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<List<ParentDropdownModel>> GetDropdown(GetRestrictionTypeDropdownQuery request)
        {
            try
            {
                QueryBuilder query = new();
                var parameters = CreateDynamicParameters();
                query.Columns = new[]
                {
                "rt.Id,rt.Name as Name"
                };
                query.Table = " Master.RestrictionType rt ";

                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "rt.IsActive= 1"
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "rt.IsDeleted =0;"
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
