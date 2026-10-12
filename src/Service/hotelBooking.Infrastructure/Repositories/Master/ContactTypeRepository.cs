using Dapper;
using hotelBooking.Application.Contracts.Persistence.Master;
using hotelBooking.Application.Features.Master.Command.DeleteContactType;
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
using hotelBooking.Application.Features.Master.Queries.GetContactTypeList.Dto;
using hotelBooking.Application.Features.Master.Queries.GetContactTypeList;
using hotelBooking.Application.Features.Master.Queries.GetContactTypeDetails;
using hotelBooking.Application.Features.Master.Queries.GetAllContactType.Model;
using hotelBooking.Application.Features.Master.Queries.GetAllContactType;

namespace hotelBooking.Infrastructure.Repositories.Master
{
    public class ContactTypeRepository : RepositoryBase<ContactType>, IContactTypeRepository
    {
        public ContactTypeRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
        }

        public async Task<int> Delete(DeleteContactTypeCommand model)
        {
            try
            {
                string _selectQuery = "Update Master.ContactType set IsDeleted=1 Where Id = @ContactType";
                var parameters = new DynamicParameters();
                parameters.Add("ContactType", model.Id, DbType.Guid);
                using (var connection = CreateConnection())
                {
                    return (await connection.ExecuteAsync(_selectQuery, parameters));
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<ContactTypePaginationDto> GetListAsync(GetContactTypeListQuery model)
        {
            var data = new ContactTypePaginationDto(model.PaginationSetting);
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
                query.Table = "Master.ContactType";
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
                    data.ContactTypeList = ds.Read<ContactTypeDto>().ToList();
                    data.PaginationSetting.TotalRows = ds.Read<int>().Single();
                }
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<ContactTypeDto> GetDetail(GetContactTypeDetailQuery model)
        {
            try
            {
                string _selectQuery = "SELECT * FROM Master.ContactType Where Id = @ContactTypeId";
                var parameters = new DynamicParameters();
                parameters.Add("ContactTypeId", model.Id, DbType.Guid);
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryFirstAsync<ContactTypeDto>(_selectQuery, parameters));
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<List<BasicContactTypeDto>> GetAllAsync(GetAllContactTypeQuery model)
        {
            try
            {
                string _selectQuery = "SELECT Id,Name FROM Master.ContactType Where IsDeleted = 0 and IsActive =1";
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryAsync<BasicContactTypeDto>(_selectQuery)).ToList();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

    }
}
