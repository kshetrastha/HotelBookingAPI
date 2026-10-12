using Dapper;
using hotelBooking.Application.Contracts.Persistence.Master;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Application.Features.Master.Command.DeleteCancellationPolicy;
using hotelBooking.Application.Features.Master.Queries.GetAllCancellationPolicy;
using hotelBooking.Application.Features.Master.Queries.GetAllPhotoCategory.Model;
using hotelBooking.Application.Features.Master.Queries.GetCancellationPolicyDetail;
using hotelBooking.Application.Features.Master.Queries.GetCancellationPolicyList;
using hotelBooking.Application.Features.Master.Queries.GetCancellationPolicyList.Dto;
using hotelBooking.Application.Features.Master.Queries.GetClientTypeList.Dto;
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
    public class CancellationPolicyRepository : RepositoryBase<CancellationPolicy>, ICancellationPolicyRepository
    {
        public CancellationPolicyRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
        }

        public async Task<int> Delete(DeleteCancellationPolicyCommand command)
        {
            try
            {
                string _selectQuery = "Update Master.CancellationPolicy set IsDeleted= 1 Where Id = @ClientTypeId";
                var parameters = new DynamicParameters();
                parameters.Add("ClientTypeId", command.Id, DbType.Guid);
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

        public async Task<List<ParentDropdownModel>> GetAllAsync(GetAllCancellationPolicyQuery model)
        {
            try
            {
                string _selectQuery = "SELECT Id,Name FROM Master.CancellationPolicy Where IsDeleted = 0 and IsActive =1";
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryAsync<ParentDropdownModel>(_selectQuery)).ToList();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<CancellationPolicyDto> GetDetails(GetCancellationPolicyDetailQuery query)
        {
            try
            {
                string _selectQuery = "SELECT * FROM Master.CancellationPolicy Where Id = @PolicyId";
                var parameters = new DynamicParameters();
                parameters.Add("PolicyId", query.Id, DbType.Guid);
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryFirstAsync<CancellationPolicyDto>(_selectQuery, parameters));
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<CancellationPolicyPaginationDto> GetListAsync(GetCancellationPolicyListQuery model)
        {
            var data = new CancellationPolicyPaginationDto(model.PaginationSetting);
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
                query.Table = "Master.CancellationPolicy";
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
                    data.PolicyList = ds.Read<CancellationPolicyDto>().ToList();
                    data.PaginationSetting.TotalRows = ds.Read<int>().Single();
                }
                return data;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
