using Dapper;
using hotelBooking.Application.Contracts.Persistence.Client;
using hotelBooking.Application.Features.Client.Queries.GetSearchHotel;
using hotelBooking.Application.Features.Client.Queries.HotelDetail;
using hotelBooking.Application.Features.Client.Queries.RoomDetail;
using hotelBooking.Application.Features.Utilities.Queries.GetAvailableLocation;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Domain.Entities.Utilities.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence;
using hotelBooking.Infrastructure.Persistence.Context;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace hotelBooking.Infrastructure.Repositories.Client
{
    public class HotelSearchService : DbConnector, IHotelSearchService
    {
        private readonly RepositoryContext _repositoryContext;

        public HotelSearchService(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
            _repositoryContext = repositoryContext;
        }

        public async Task<SearchHotelPaginatedDto> GetData(HotelSearchQuery query)
        {
            try
            {
                SearchHotelPaginatedDto model = new();
                using (var connection = CreateConnection())
                {
                    var lookup = new Dictionary<Guid, SearchDetailDto>();
                    const int pageSize = 25;
                    var safePageNum = query.PageNum <= 0 ? 1 : query.PageNum;
                    var startRow = 1;

                    var checkInDateTime = query.CheckInDate.ToDateTime(TimeOnly.MinValue);
                    var checkOutDateTime = query.CheckOutDate.ToDateTime(TimeOnly.MinValue);

                    var tvp = new DataTable();
                    tvp.Columns.Add("Adult", typeof(int));
                    tvp.Columns.Add("Child", typeof(int));
                    foreach (var pair in query.PAX)
                    {
                        tvp.Rows.Add(pair.Adult, pair.Child);
                    }

                    var param = new DynamicParameters();
                    param.Add("@CheckInDate", checkInDateTime, DbType.Date);
                    param.Add("@CheckOutDate", checkOutDateTime, DbType.Date);
                    param.Add("@Room", query.Room);
                    param.Add("@AdultChildPair", tvp.AsTableValuedParameter("dbo.AdultChildPair"));
                    param.Add("@City", query.City);
                    param.Add("@Origin", query.Origin);
                    param.Add("@OrderBy", query.OrderBy);
                    param.Add("@IsAsc", query.IsAsc ? "ASC" : "DESC");
                    param.Add("@StartRow", startRow);
                    param.Add("@EndRow", safePageNum * pageSize);


                    var ds = await connection.QueryMultipleAsync("SP_SearchHotel",
                        param,
                        commandType: CommandType.StoredProcedure);

                    model.DataList = ds.Read<SearchDetailDto, FacilitiesSearchDto, SearchDetailDto>
                        ((hotel, facilities) =>
                        {
                            if (!lookup.TryGetValue(hotel.HotelDetailsId, out var currentHotel))
                            {
                                lookup.Add(hotel.HotelDetailsId, hotel);
                                currentHotel = hotel;
                                currentHotel.Facilities = new List<FacilitiesSearchDto>();
                            }
                            if (facilities != null && !string.IsNullOrWhiteSpace(facilities.Name))
                            {
                                currentHotel.Facilities.Add(facilities);
                            }
                            return currentHotel;
                        }, splitOn: "HotelId").Distinct().ToList();
                    model.TotalRow = ds.Read<int>().Single();
                }

                return model;
            }
            catch(Exception ex)
            {
                return new();

            }
          
        }

        public async Task<List<AvailableLocationDto>> GetLocation(GetAvailableLocationQuery query, Guid? UserId)
        {
            using (var connection = CreateConnection())
                return (await connection.QueryAsync<AvailableLocationDto>("SP_HotelAndLocations",
                    new
                    {
                        SearchKey = query.SearchKey,
                        UserId = UserId
                    },
                    commandType: CommandType.StoredProcedure)).ToList();
        }

        public async Task<HotelDetailSearchDto> GetDetail(SearchHotelDetailQuery query)
        {
            HotelDetailSearchDto model = new();
            using (var connection = CreateConnection())
            {
                // Get Basic Hotel Details
                var ds = await connection.QueryMultipleAsync("SP_GetHotelDetails",
                            new
                            {
                                HotelId = query.HotelId,
                                Origin = query.Origin,
                            },
                            commandType: CommandType.StoredProcedure);
                model = ds.Read<HotelDetailSearchDto>().Single();
                model.ImageList = ds.Read<ImageSearchDto>().ToList();
                model.Amenities = ds.Read<FacilitiesSearchDto>().ToList();
                model.Facilities = ds.Read<FacilitiesSearchDto>().ToList();
                model.PopularLandmarks = ds.Read<LandmarkSearchDto>().ToList();

                //Get hotel Room informations
                List<BeddingRoomTypeSearchDto> roomTypeList = new();
                var lookup = new Dictionary<Guid, BeddingRoomTypeSearchDto>();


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
                param.Add("@HotelId", query.HotelId);
                param.Add("@Origin", query.Origin);
                var hd = (await connection.QueryAsync<BeddingRoomTypeSearchDto, RateList, FacilitiesSearchDto, ClientCancellationDto, BeddingRoomTypeSearchDto>("SP_GetAvailableBeddingRoomType",
                (room, rates, facilities, cancellations) =>
                {
                    if (!lookup.TryGetValue(room.Id, out var roomGroup))
                    {
                        lookup.Add(room.Id, roomGroup = room);
                        roomGroup.Facilities = new List<FacilitiesSearchDto>();
                        roomGroup.Rates = new List<RateList>();
                    }

                    var existingRate = roomGroup.Rates.FirstOrDefault(mp => mp.RateplanId == rates.RateplanId && mp.Amount == rates.Amount);
                    if (existingRate == null && rates != null)
                    {
                        existingRate = rates;
                        existingRate.CancellationList = new List<ClientCancellationDto>();
                        roomGroup.Rates.Add(existingRate);
                    }

                    if (existingRate != null && cancellations != null)
                        if (!existingRate.CancellationList.Select(x => x.CancellationId).Contains(cancellations.CancellationId))
                        {
                            existingRate.CancellationList.Add(cancellations);
                        }

                    if (roomGroup.Facilities != null && facilities != null && !string.IsNullOrWhiteSpace(facilities.Name))
                    {
                        if (!roomGroup.Facilities.Where(x => x.Name == facilities.Name).Any())
                            roomGroup.Facilities.Add(facilities);
                    }
                    return room;
                }, param, splitOn: "RatePlanId, BeddingRoomTypeMatrixId, CancellationId", commandType: CommandType.StoredProcedure)).ToList();
                model.BeddingList = hd.Where(x => x.Rates != null && x.Rates.Any()).ToList();
            }

            return model;
        }

        public async Task<RoomDetailSearchDto> GetDetail(GetRoomDetailQuery query)
        {
            RoomDetailSearchDto model = new();
            using (var connection = CreateConnection())
            {
                var ds = await connection.QueryMultipleAsync("SP_GetHotelRoomDetails",
                            new
                            {
                                BeddingRoomTypeMatrixId = query.BeddingRoomTypeMatrixId,
                                Origin = query.Origin,
                            },
                            commandType: CommandType.StoredProcedure);
                model = ds.Read<RoomDetailSearchDto>().Single();
                model.Amenities = ds.Read<FacilitiesSearchDto>().ToList();
                model.Facilities = ds.Read<FacilitiesSearchDto>().ToList();
                model.Attributes = ds.Read<RoomAttributes>().ToList();
                model.Images = ds.Read<ImageSearchDto>().ToList();
            }
            return model;
        }
    }
}
