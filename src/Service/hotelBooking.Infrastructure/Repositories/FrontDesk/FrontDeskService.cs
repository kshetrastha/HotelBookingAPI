using Dapper;
using hotelBooking.Application.Contracts.Persistence.FrontDesk;
using hotelBooking.Application.Features.FrontDesk.Queries.FrontDeskPriceList;
using hotelBooking.Application.Features.FrontDesk.Queries.RoomTypeWithAllotment;
using hotelBooking.Domain.Entities.FrontDesk.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence;
using hotelBooking.Infrastructure.Persistence.Context;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace hotelBooking.Infrastructure.Repositories.FrontDesk;
public class FrontDeskService : DbConnector, IFrontDeskService
{
    public FrontDeskService(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
    {
    }

    public async Task<List<RoomTypeAllotmentDto>> GetRoomType(RoomTypeWithAllotmentQuery query)
    {
        using (var connection = CreateConnection())
            return (await connection.QueryAsync<RoomTypeAllotmentDto>("SP_FrontDeskSearch",
                new
                {
                    CheckInDate = query.CheckInDate,
                    CheckOutDate = query.CheckOutDate,
                    HotelDetailsId = query.HotelDetailsId,
                },
                commandType: CommandType.StoredProcedure)).ToList();
    }

    public async Task<List<FrontDeskRateDto>> GetPriceList(FrontDeskPriceListQuery query)
    {
        using (var connection = CreateConnection())
            return (await connection.QueryAsync<FrontDeskRateDto>("SP_FrontDeskRates",
                new
                {
                    CheckInDate = query.CheckInDate,
                    CheckOutDate = query.CheckOutDate,
                    RatePlanId = query.RatePlanId,
                    BeddingRoomTypeMatrixId = query.BeddingRoomTypeMatrixId,
                },
                commandType: CommandType.StoredProcedure)).ToList();
    }
}
