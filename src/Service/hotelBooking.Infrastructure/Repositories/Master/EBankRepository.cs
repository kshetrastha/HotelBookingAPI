using Dapper;
using hotelBooking.Application.Contracts.Persistence.Master;
using hotelBooking.Application.Exceptions;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelDropdown;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Application.Features.Master.Command.DeleteEBank;
using hotelBooking.Application.Features.Master.Queries.EBankDetail;
using hotelBooking.Application.Features.Master.Queries.EBankDropdown;
using hotelBooking.Application.Features.Master.Queries.EBankList;
using hotelBooking.Application.Features.Master.Queries.EBankList.Dto;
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
    public class EBankRepository : RepositoryBase<EBankCode>, IEBankRepository
    {
        public EBankRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
        }

        public async Task<int> Delete(DeleteEBankCommand command)
        {
            string _selectQuery = "Update Master.EBankCode set IsDeleted= 1 Where Id = @Id";
            var parameters = new DynamicParameters();
            parameters.Add("Id", command.Id, DbType.Guid);
            using (var connection = CreateConnection())
            {
                return (await connection.ExecuteAsync(_selectQuery, parameters));
            }
        }

        public async Task<EBankCodeDto> GetDetails(EBankDetailQuery query)
        {
            string _selectQuery = "SELECT * FROM Master.EBankCode Where Id = @Id";
            var parameters = new DynamicParameters();
            parameters.Add("Id", query.Id, DbType.Guid);
            using (var connection = CreateConnection())
            {
                return (await connection.QueryFirstAsync<EBankCodeDto>(_selectQuery, parameters));
            }
        }

        public async Task<EBankPaginationDto> GetListAsync(EBankListQuery model)
        {
            var data = new EBankPaginationDto(model.PaginationSetting);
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
                query.Table = "Master.EBankCode";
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
                    data.DataList = ds.Read<EBankCodeDto>().ToList();
                    data.PaginationSetting.TotalRows = ds.Read<int>().Single();
                }
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<ParentDropdownModel>> GetDropdown(EBankDropdownQuery model)
        {
            string query = $"SELECT Top 10 Id,Bank as Name FROM Master.EBankCode Where Bank like ('%{model.Keyword}%') AND IsDeleted=0 and IsActive=1";
            using var connection = CreateConnection();
            var ds = await connection.QueryMultipleAsync(query, commandType: CommandType.Text);
            return ds.Read<ParentDropdownModel>().ToList();
        }
    }
}
