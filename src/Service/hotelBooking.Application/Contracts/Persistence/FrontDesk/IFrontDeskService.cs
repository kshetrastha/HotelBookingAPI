using hotelBooking.Application.Features.FrontDesk.Queries.FrontDeskPriceList;
using hotelBooking.Application.Features.FrontDesk.Queries.RoomTypeWithAllotment;
using hotelBooking.Domain.Entities.FrontDesk.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.FrontDesk;
public interface IFrontDeskService
{
    Task<List<RoomTypeAllotmentDto>> GetRoomType(RoomTypeWithAllotmentQuery request);
    Task<List<FrontDeskRateDto>> GetPriceList(FrontDeskPriceListQuery query);
}
