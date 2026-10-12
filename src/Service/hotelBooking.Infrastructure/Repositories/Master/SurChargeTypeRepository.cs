using Dapper;
using hotelBooking.Application.Contracts.Persistence.Master;
using hotelBooking.Application.Features.Master.Command.DeleteSurChargeType;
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
using hotelBooking.Application.Features.Master.Queries.GetSurChargeTypeList;
using hotelBooking.Application.Features.Master.Queries.GetSurChargeTypeList.Dto;
using hotelBooking.Application.Features.Master.Queries.GetSurChargeTypeDetail;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Application.Features.Master.Queries.GetAllCancellationPolicy;
using hotelBooking.Application.Features.Master.Queries.GetSurChargeTypeDropdown;

namespace hotelBooking.Infrastructure.Repositories.Master
{
    public class SurChargeTypeRepository: RepositoryBase<SurChargeType>, ISurChargeTypeRepository
    {
        public SurChargeTypeRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {

        }
        public async Task<int> Delete(DeleteSurChargeTypeCommand model)
        {
            try
            {
                string _selectQuery = "Update Master.SurChargeType set IsDeleted=1 Where Id = @SurchargeTypeId";
                var parameters = new DynamicParameters();
                parameters.Add("SurchargeTypeId", model.Id, DbType.Guid);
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
        public async Task<SurChargeTypePaginationDto> GetListAsync(GetSurChargeTypeListQuery model)
        {
            var data = new SurChargeTypePaginationDto(model.PaginationSetting);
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
                query.Table = "Master.SurChargeType";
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
                    data.SurChagreTypeList = ds.Read<SurChargeTypeDto>().ToList();
                    data.PaginationSetting.TotalRows = ds.Read<int>().Single();
                }
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<SurChargeTypeDto> GetDetail(GetSurChargeTypeDetailQuery model)
        {
            try
            {
                string _selectQuery = "SELECT * FROM Master.SurChargeType Where Id = @surChangTypeId";
                var parameters = new DynamicParameters();
                parameters.Add("surChangTypeId", model.Id, DbType.Guid);
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryFirstAsync<SurChargeTypeDto>(_selectQuery, parameters));
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<List<ParentDropdownModel>> GetDropdown(GetSurchargeTypeDropdownQuery model)
        {
            try
            {
                string _selectQuery = "SELECT Id,Name FROM Master.SurChargeType Where IsDeleted = 0 and IsActive =1";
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
    }
}
