using Dapper;
using hotelBooking.Application.Contracts.Persistence.Hotel;
using hotelBooking.Application.Features.Hotel.Queries.PopularLandmarkList;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;

namespace hotelBooking.Infrastructure.Repositories.Hotel
{
    public class PopularLandmarkRepository : RepositoryBase<PopularLandmark>, IPopularLandmarkRepository
    {
        public PopularLandmarkRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
        }

        public async Task<List<PopularLandmarkDto>> GetList(GetPopularLandmarkListQuery request)
        {
            var _query = $@"SELECT Id,Name,Type,HotelDetailId,Distance FROM Hotel.PopularLandmark where HotelDetailId ='{request.HotelId}'";
            using var connection = CreateConnection();
            return (await connection.QueryAsync<PopularLandmarkDto>(_query)).ToList();
        }
    }
}
