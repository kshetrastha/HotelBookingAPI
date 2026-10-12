using Dapper;
using hotelBooking.Application.Contracts.Persistence.HotelRates;
using hotelBooking.Application.Features.HotelRates.Command.DeleteChargeables;
using hotelBooking.Application.Features.HotelRates.Queries.GetAllRates.Model;
using hotelBooking.Application.Features.HotelRates.Queries.GetChargeableDetail;
using hotelBooking.Application.Features.HotelRates.Queries.GetChargeableDetail.Model;
using hotelBooking.Application.Features.HotelRates.Queries.GetChargeableList;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using hotelBooking.Domain.Entities.RoomRates.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.HotelRates
{
    public class ChargeablesRepository : RepositoryBase<Chargeables>, IChargeablesRepository
    {
        private readonly RepositoryContext _repositoryContext;

        public ChargeablesRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
            _repositoryContext = repositoryContext;
        }

        public async Task<int> Delete(DeleteChargeablesCommand model)
        {
            try
            {
                string _selectQuery = "Update HotelRate.Chargeables set IsDeleted= 1 Where Id = @chargeableId";
                var parameters = new DynamicParameters();
                parameters.Add("chargeableId", model.Id, DbType.Guid);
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

        public async Task<ChargeableDetailModel> GetDetail(GetChargeableDetailQuery query)
        {
            QueryBuilder _query = new();
            var _queryParameters = CreateDynamicParameters();
            _query.Columns = new string[]
            {
                "*"
            };
            _query.Table = $"HotelRate.Chargeables";
            _query.Conditions.Add(new QueryCondition()
            {
                Condition = "Id = @Id"
            });
            _queryParameters.Add("Id", query.Id, DbType.Guid);

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());
            using (var connection = CreateConnection())
            {
                return (await connection.QueryFirstAsync<ChargeableDetailModel>(sql.ToString(), _queryParameters));
            }
        }

        public async Task<List<ChargeablesDto>> GetList(GetChargeableListQuery query)
        {
            QueryBuilder _query = new();
            var _queryParameters = CreateDynamicParameters();
            _query.Columns = new string[]
            {
                "StartDate,EndDate,Id,Name,Amount,Markup"
            };
            _query.Table = $"HotelRate.Chargeables";
            _query.Conditions.Add(new QueryCondition()
            {
                Condition = "RatePlanId = @RatePlanId"
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "IsDeleted=0 AND IsActive =1"
            });
            _queryParameters.Add("RatePlanId", query.RatePlanId, DbType.Guid);

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());
            using (var connection = CreateConnection())
            {
                return (await connection.QueryAsync<ChargeablesDto>(sql.ToString(), _queryParameters)).ToList();
            }
        }

        public void UpdateDetail(Chargeables model)
        {
            try
            {
                var data = _repositoryContext.Chargeables.FirstOrDefault(x => x.Id == model.Id);
                if (data == null)
                    _repositoryContext.Add(model);
                else
                {
                    data.StartDate = model.StartDate;
                    data.EndDate = model.EndDate;
                    data.IsDeleted = false;
                    data.Name = model.Name;
                    data.Amount = model.Amount;
                    data.Description = model.Description;
                    data.Markup = model.Markup;
                    data.IsPerNightPerPax = model.IsPerNightPerPax;
                    data.IsChargedUpfront = model.IsChargedUpfront;
                    data.IsChild = model.IsChild;
                    _repositoryContext.Update(data);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }


    }
}
