using Dapper;
using hotelBooking.Application.Contracts.Persistence.Client;
using hotelBooking.Application.Features.Client.Queries.GetSearchHotel;
using hotelBooking.Application.Features.Client.Queries.RoomConfirmation;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence;
using hotelBooking.Infrastructure.Persistence.Context;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace hotelBooking.Infrastructure.Repositories.Client
{
    public class HotelBookingService : DbConnector, IHotelBookingService
    {
        public HotelBookingService(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {

        }
        public async Task<RoomConfirmationDto> GetData(RoomConfirmationQuery query)
        {
            var tvp = new DataTable();
            tvp.Columns.Add("Adult", typeof(int));
            tvp.Columns.Add("Child", typeof(int));
            foreach (var pair in query.PAX)
            {
                tvp.Rows.Add(pair.Adult, pair.Child);
            }
            var checkInDateTime = query.CheckInDate.ToDateTime(TimeOnly.MinValue);
            var checkOutDateTime = query.CheckOutDate.ToDateTime(TimeOnly.MinValue);

            var param = new DynamicParameters();
            param.Add("@CheckInDate", checkInDateTime, DbType.Date);
            param.Add("@CheckOutDate", checkOutDateTime, DbType.Date);
            param.Add("@Room", query.Room);
            param.Add("@AdultChildPair", tvp.AsTableValuedParameter("dbo.AdultChildPair"));
            param.Add("@City", query.City);
            param.Add("@Origin", query.Origin);
            param.Add("@hotelIds", string.Join(',', query.roomList.Select(x => $"'{x.HotelId}'").Distinct()));

            RoomConfirmationDto model = new();
            model.Room = query.Room;
            model.Adult = query.Adult;
            model.Child = query.Child;
            model.roomList = query.roomList;
            model.Nationality = query.Nationality;
            model.DateRange = query.DateRange;
            model.PAX = query.PAX;

            using (var connection = CreateConnection())
            {
                var lookup = new Dictionary<Guid, SearchDetailDto>();

                var ds = await connection.QueryMultipleAsync("SP_RoomConfirmation", param, commandType: CommandType.StoredProcedure);

                model.HotelList = ds.Read<SearchDetailDto>().Distinct().ToList();
            }

            return model;
        }
    }
}
