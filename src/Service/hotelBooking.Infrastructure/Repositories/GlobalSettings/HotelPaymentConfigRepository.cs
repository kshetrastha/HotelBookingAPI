using Dapper;
using hotelBooking.Application.Contracts.Persistence.GlobalSettings;
using hotelBooking.Application.Features.GlobalConfiguration.Queries.GetAllPaymentConfig;
using hotelBooking.Application.Features.GlobalConfiguration.Queries.GetAllPaymentConfig.Dto;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelConfiguration.Dto;
using hotelBooking.Domain.Entities.GlobalSettings.DatabaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using hotelBooking.Shared.PaymentModel.SenangPayModels;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace hotelBooking.Infrastructure.Repositories.GlobalSettings
{
    public class HotelPaymentConfigRepository : RepositoryBase<HotelPaymentConfig>, IHotelPaymentConfigRepository
    {
        public HotelPaymentConfigRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
        }

        public async Task<PaymentConfigPaginationModel> GetAll(GetAllPaymentConfigQuery model)
        {
            var data = new PaymentConfigPaginationModel(model.PaginationSetting);
            try
            {
                var ord = model.PaginationSetting.OrderBy;
                if (string.IsNullOrWhiteSpace(model.PaginationSetting.OrderBy))
                    ord = "hpc.Id";
                var prms = CreateDynamicParameters();
                QueryBuilder query = new QueryBuilder();
                query.Columns = new string[]
                {
                    "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (model.PaginationSetting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
                   "hpc.Id, hpc.Name, hpc.Email, hpc.AccountNumber, hpc.AccountType, hpc.HotelDetailsId, hd.Name as HotelName",
                };
                query.Table = "Setting.HotelPaymentConfig hpc";
                query.JoinCluses.Add(new QueryJoinClause()
                {
                    Subject = "Hotel.HotelDetails hd",
                    JoinMethod = JoinOptions.InnerJoin,
                    Criteria = "hd.Id = hpc.HotelDetailsId"
                });

                if (!string.IsNullOrWhiteSpace(model.Keyword))
                {
                    query.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.AND,
                        Condition = "(hd.Name Like @Keyword)"
                    });
                    prms.Add("Keyword", "%" + model.Keyword + "%");
                }
                if (model.ActiveStatus > 0)
                {
                    var statusCheck = model.ActiveStatus == 1 ? "1" : "0";
                    query.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.AND,
                        Condition = $"(hd.IsActive={statusCheck})"
                    });
                }
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(hd.IsDeleted=0)"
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
                    data.DataList = ds.Read<SenangPayConfigDto>().ToList();
                    data.PaginationSetting.TotalRows = ds.Read<int>().Single();
                }
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<SenangBankingDetail> GetDetail(Guid HotelDetailsId)
        {
            QueryBuilder query = new QueryBuilder();
            query.Columns = new string[]
            {
                "hpc.Name, hpc.Email, hpc.AccountNumber, hpc.AccountType, meb.Bank as BankName,meb.Code as eBankerCode",
            };
            query.Table = "Setting.HotelPaymentConfig hpc";
            query.JoinCluses.Add(new QueryJoinClause()
            {
                Subject = "Master.EBankCode meb",
                JoinMethod = JoinOptions.InnerJoin,
                Criteria = "hpc.EBankCodeId = meb.Id"
            });
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"(hpc.HotelDetailsId ='{HotelDetailsId}')"
            });
            using (var connection = CreateConnection())
            {
                var sql = query.BuildQuery();
                return (await connection.QueryAsync<SenangBankingDetail>(sql, null)).FirstOrDefault();
            }
        }
    }
}