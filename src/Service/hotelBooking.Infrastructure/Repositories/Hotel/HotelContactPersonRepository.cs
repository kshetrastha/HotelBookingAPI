using Dapper;
using hotelBooking.Application.Contracts.Persistence.Hotel;
using hotelBooking.Application.Features.Hotel.Queries.GetContactPersonDetail;
using hotelBooking.Application.Features.Hotel.Queries.GetContactPersonList.Dto;
using hotelBooking.Application.Features.Hotel.Queries.GetContactPersonList;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;
using System.Data;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using System.Text;
using hotelBooking.Application.Features.Hotel.Command.DeleteHotelContactPerson;

namespace hotelBooking.Infrastructure.Repositories.Hotel
{
    public class HotelContactPersonRepository : RepositoryBase<HotelContactPerson>, IHotelContactPersonRepository
    {
        string _selectQuery = "SELECT * FROM Hotel.HotelContactPerson Where HotelDetailsId = @HotelId";
        public HotelContactPersonRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
        }
        public async Task<HotelContactPersonPaginationDto> GetListAsync(GetContactPersonListQuery model)
        {
            var data = new HotelContactPersonPaginationDto(model.PaginationSetting);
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
                query.Table = "Hotel.HotelContactPerson";
                if (!string.IsNullOrWhiteSpace(model.Name))
                {
                    query.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.AND,
                        Condition = "(Name Like @Keyword)"
                    });
                    prms.Add("Keyword", "%" + model.Name + "%");
                }
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(HotelDetailsId = @HotelId)"
                });                
                
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(IsActive = 1 and IsDeleted=0)"
                });
                prms.Add("HotelId", model.HotelId,DbType.Guid);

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
                    data.ContactPersonList = ds.Read<HotelContactPersonDto>().ToList();
                    data.PaginationSetting.TotalRows = ds.Read<int>().Single();
                }
                return data;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<List<HotelContactPersonDto>> GetAllAsync(int hotelId)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("HotelId", hotelId, DbType.Guid);
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryAsync<HotelContactPersonDto>(_selectQuery, parameters)).ToList();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<HotelContactPersonDetail> GetHotelContactPersonByIdAsync(GetContactPersonDetailQuery model)
        {
            try
            {
                _selectQuery = "SELECT * FROM Hotel.HotelContactPerson Where Id=@Id";
                var parameters = new DynamicParameters();
                parameters.Add("Id", model.ContactPersonId, DbType.Guid);
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryFirstAsync<HotelContactPersonDetail>(_selectQuery, parameters));
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<int> Delete(DeleteHotelContactPersonCommand model)
        {
            try
            {
                string _selectQuery = "Update Hotel.HotelContactPerson set IsDeleted=1 Where Id = @ContacPersonId";
                var parameters = new DynamicParameters();
                parameters.Add("ContacPersonId", model.Id, DbType.Guid);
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
    }
}
