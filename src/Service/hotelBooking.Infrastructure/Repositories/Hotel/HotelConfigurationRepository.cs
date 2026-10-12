using Dapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Hotel;
using hotelBooking.Application.Features.Hotel.Command.DeleteChildConfiguration;
using hotelBooking.Application.Features.Hotel.Command.UpdateHotelPayment;
using hotelBooking.Application.Features.Hotel.Queries.GetChildAgeDropdown;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelConfiguration;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelConfiguration.Dto;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelPaymentConfig;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using hotelBooking.Shared.ResponseMessage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.Hotel
{
    public class HotelConfigurationRepository : RepositoryBase<HotelConfiguration>, IHotelConfigurationRepository
    {
        private readonly RepositoryContext _repositoryContext;

        public HotelConfigurationRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
            _repositoryContext = repositoryContext;
        }

        public async Task<HotelConfigurationDetailModel> GetDetails(GetHotelConfigurationQuery request)
        {
            try
            {
                var result = await RepositoryContext.HotelConfiguration.Where(x => x.HotelDetailsId == request.HotelId)
                    .Include(x => x.ChildConfig).Select(x => new HotelConfigurationDetailModel
                    {
                        Id = x.Id,
                        TotalStories = x.TotalStories,
                        ChildAge = x.ChildAge,
                        GroupNumber = x.GroupNumber,
                        HotelCurrency = x.HotelCurrency,
                        HotelDetailsId = x.HotelDetailsId,
                        InfantAge = x.InfantAge,
                        IsAllowOverBooking = x.IsAllowOverBooking,
                        ChildConfig = x.ChildConfig.Where(c => !c.IsDeleted && x.IsActive).Select(c => new ChildConfigModel
                        {
                            FromAge = c.FromAge,
                            Id = c.Id,
                            Name = c.Name,
                            ToAge = c.ToAge
                        }).ToList(),
                    }).FirstOrDefaultAsync();
                return result;
            }
            catch (Exception ex)
            {
                return new HotelConfigurationDetailModel();
            }
        }

        public async Task<HotelConfigurationDetailModel> GetDetail(GetHotelConfigurationQuery request)
        {
            try
            {
                QueryBuilder query = new();
                var parameters = CreateDynamicParameters();
                query.Columns = new[]
                {
                "hc.Id,hc.TotalStories,hc.ChildAge,hc.GroupNumber,hc.HotelCurrency,hc.HotelDetailsId,hc.InfantAge,hc.IsAllowOverBooking"
                };
                query.Table = " Hotel.HotelConfiguration  hc ";

                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "hc.HotelDetailsId = @HotelId"
                });
                parameters.Add("HotelId", request.HotelId, DbType.Guid);
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(query.BuildQuery());
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryAsync<HotelConfigurationDetailModel>(sql.ToString(), parameters)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                return new HotelConfigurationDetailModel();
            }
        }

        public async Task<int> Delete(DeleteChildConfigurationCommand model)
        {
            try
            {
                string _selectQuery = "Update Hotel.ChildConfig set IsDeleted= 1 Where Id = @configId";
                var parameters = new DynamicParameters();
                parameters.Add("configId", model.Id, DbType.Guid);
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

        public async Task<List<ParentDropdownModel>> GetChildAgeDropdown(GetChildAgeDropdownQuery request)
        {
            try
            {
                QueryBuilder query = new();
                var parameters = CreateDynamicParameters();
                query.Columns = new[]
                {
                "Cc.Id ,Cc.[Name] AS Name"
                };
                query.Table = " Hotel.ChildConfig Cc ";

                query.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.InnerJoin,
                    Subject = "Hotel.HotelConfiguration Hc ",
                    Criteria = "Hc.Id = Cc.HotelConfigurationId "
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "Hc.HotelDetailsId = @HotelId"
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "Cc.IsActive = 1 "
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "Cc.IsDeleted = 0"
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "Hc.IsActive = 1 "
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = " Hc.IsDeleted = 0 "
                });
                parameters.Add("HotelId", request.HotelId, DbType.Guid);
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

        public async Task<HotelPaymentConfigDto> GetPaymentDetails(GetHotelPaymentConfigQuery request)
        {
            HotelPaymentConfigDto model = new();
            var data = FindByCondition(x => x.HotelDetailsId == request.HotelDetailsId, false).FirstOrDefault();
            model.Id = data is null ? new Guid() : data.Id;
            model.HotelDetailsId = data is null ? request.HotelDetailsId : data.HotelDetailsId;
            model.SenangPayMerchantId = data is null ? string.Empty : data.SenangPayMerchantId;
            return model;
        }

        public async Task<ResponseModel<string>> UpdateHotelPayments(UpdateHotelPaymentCommand request)
        {
            var msg = MessageConstants.UpdatedSuccess("Payment Configuration");
            if (request.Id == Guid.Empty)
            {
                return new ResponseModel<string>()
                {
                    Succeeded = false,
                    Message = "Please add configuration before adding payment config."
                };
            }
            else
            {
                var data = FindById(request.Id);
                data.SenangPayMerchantId = request.SenangPayMerchantId;
                Update(data);
                await _repositoryContext.SaveChangesAsync();
            }
            return new ResponseModel<string>()
            {
                Succeeded = true,
                Message = msg
            };
        }
    }
}
