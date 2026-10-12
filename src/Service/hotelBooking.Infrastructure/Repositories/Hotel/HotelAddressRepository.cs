using Dapper;
using hotelBooking.Application.Contracts.Persistence.Hotel;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelAddressDetail;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelAddressList;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace hotelBooking.Infrastructure.Repositories.Hotel
{
    public class HotelAddressRepository : RepositoryBase<HotelAddress>, IHotelAddressRepository
    {
        string _selectQuery = "SELECT * FROM Hotel.HotelAddress Where ";
        public HotelAddressRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
        }

        public async Task<List<HotelAddressDto>> GetAll(GetHotelAddressListQuery model)
        {
            try
            {
                _selectQuery += "HotelDetailsId = @HotelId and IsActive= 1 and IsDeleted= 0";
                var parameters = new DynamicParameters();
                parameters.Add("HotelId", model.HotelId, DbType.Guid);
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryAsync<HotelAddressDto>(_selectQuery, parameters)).ToList();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<HotelAddressDto> GetHotelAddressDetail(GetHotelAddressDetailQuery model)
        {
            try
            {
                _selectQuery += "Id=@Id";
                var parameters = new DynamicParameters();
                parameters.Add("Id", model.Id, DbType.Guid);
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryAsync<HotelAddressDto>(_selectQuery, parameters)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
