using Dapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Hotel;
using hotelBooking.Application.Features.Hotel.Command.UpdateHotelTransaction;
using hotelBooking.Application.Features.Hotel.Queries.BookingList;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelTransaction;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelTransaction.Dto;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using hotelBooking.Shared.ResponseMessage;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.Hotel
{
    public class HotelTranscationRepository : RepositoryBase<HotelTranscation>, IHotelTranscationRepository
    {
        private readonly RepositoryContext _repositoryContext;

        public HotelTranscationRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
            _repositoryContext = repositoryContext;
        }

        public async Task<HotelTransactionPaginationModel> GetAll(GetHotelTransactionQuery model)
        {
            var data = new HotelTransactionPaginationModel(model.PaginationSetting);
            var ord = model.PaginationSetting.OrderBy;
            if (string.IsNullOrWhiteSpace(model.PaginationSetting.OrderBy))
                ord = "bd.CreatedDate";
            var prms = CreateDynamicParameters();
            QueryBuilder query = new QueryBuilder();
            query.Columns = new string[]
            {
                    "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (model.PaginationSetting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
                   "ht.Id,ht.HotelAmount,ht.HotelDetailsId,ht.BookingDetailId, ht.TotalAmount,ht.ComissionPercentage , bd.BookingStatus, bd.BookingNumber,bd.PaymentStatus,bd.IsPaidToHotel, " +
                   "ht.PaymentStatus as HotelPaymentStatus,ht.IsWalkIn,ht.Commission,ht.CommissionStatus ,hd.Name as HotelName,bd.CheckInDate,bd.CheckOutDate,ht.TenantId, t.Name as TenantName"
       
            };
            query.Table = "Hotel.[Transaction] ht";
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = "Booking.Detail bd",
                Criteria = "bd.Id = ht.BookingDetailId"
            });
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = "Setting.Tenants t",
                Criteria = "ht.TenantId = t.Id"
            });
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = "Hotel.HotelDetails hd",
                Criteria = "ht.HotelDetailsId = hd.Id"
            });

            if (model.HotelId != null && model.HotelId != new Guid())
            {
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = $"ht.HotelDetailsId = '{model.HotelId}'"
                });
            }
            if (model.startDate != null)
            {
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = $"bd.CreatedDate >= '{model.startDate}'"
                });
            }
            
            if (model.endDate != null)
            {
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = $"bd.CreatedDate <= '{model.endDate}'"
                });
            }
            if(model.SelectedApp != null && model.SelectedApp.HasValue && model.SelectedApp.Value!= Guid.Empty)
            {
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = $"ht.TenantId = '{model.SelectedApp}'"
                });
            }
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(";WITH PAGED AS (");
            sql.AppendLine(query.BuildQuery());
            sql.AppendLine(")");
            sql.AppendLine("SELECT * FROM PAGED WHERE SNO BETWEEN @start_row AND @end_row;");
            sql.AppendLine(query.BuildCountQuery());
            prms.Add("start_row", (model.PaginationSetting.PageNum - 1) * model.PaginationSetting.PageSize + 1);
            prms.Add("end_row", model.PaginationSetting.PageNum * model.PaginationSetting.PageSize);
            try
            {
                using (var connection = CreateConnection())
                {
                    var ds = await connection.QueryMultipleAsync(sql.ToString(), prms, commandType: CommandType.Text);
                    data.TransactionList = ds.Read<HotelTransactionDetailDto>().ToList();
                    data.PaginationSetting.TotalRows = ds.Read<int>().Single();
                }
            }
            catch(Exception ex)
            {
                throw;
            }
            
            return data;
        }

        public async Task<List<HotelTransactionDetailDto>> GetAll(BookingListQuery model)
        {
            var prms = CreateDynamicParameters();
            QueryBuilder query = new QueryBuilder();
            query.Columns = new string[]
            {
                   "ht.Id,ht.HotelAmount,ht.HotelDetailsId,ht.BookingDetailId, ht.TotalAmount,ht.ComissionPercentage , bd.BookingNumber,bd.PaymentStatus,bd.IsPaidToHotel, " +
                   "ht.PaymentStatus as HotelPaymentStatus,ht.IsWalkIn,ht.Commission,ht.CommissionStatus ,hd.Name as HotelName,bd.CheckInDate,bd.CheckOutDate"
            };
            query.Table = "Hotel.[Transaction] ht";
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = "Booking.Detail bd",
                Criteria = "bd.Id = ht.BookingDetailId"
            });
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = "Hotel.HotelDetails hd",
                Criteria = "ht.HotelDetailsId = hd.Id"
            });

            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"ht.HotelDetailsId = '{model.HotelId}'"
            });

            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"bd.CreatedDate >= '{model.StartDate}'"
            });

            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"bd.CreatedDate <= '{model.EndDate}'"
            });

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(query.BuildQuery());

            using (var connection = CreateConnection())
            {
                var ds = await connection.QueryMultipleAsync(sql.ToString(), prms, commandType: CommandType.Text);
                return ds.Read<HotelTransactionDetailDto>().ToList();
            }
        }

        public async Task<ResponseModel<string>> Update(UpdateHotelTransactionCommand model)
        {
            var data = FindByCondition(x => x.BookingNumber == model.BookingNumber, true).FirstOrDefault();
            data.PaymentStatus = model.PaymentStatus;
            await UpdateAsync(data);
            await _repositoryContext.SaveChangesAsync();
            return new ResponseModel<string>()
            {
                Message = MessageConstants.UpdatedSuccess("Hotel Payment status"),
                Succeeded = true,
            };
        }
    }
}
