using hotelBooking.Application.Features.Client.Queries.GetSearchHotel;
using hotelBooking.Application.Features.Client.Queries.HotelDetail;
using hotelBooking.Application.Features.Client.Queries.RoomDetail;
using hotelBooking.Application.Features.Utilities.Queries.GetAvailableLocation;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Domain.Entities.Utilities.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.Client
{
    public interface IHotelSearchService
    {
        Task<SearchHotelPaginatedDto> GetData(HotelSearchQuery query);
        Task<List<AvailableLocationDto>> GetLocation(GetAvailableLocationQuery query, Guid? UserId);
        Task<HotelDetailSearchDto> GetDetail(SearchHotelDetailQuery query);
        Task<RoomDetailSearchDto> GetDetail(GetRoomDetailQuery query);
    }
}
