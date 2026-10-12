using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRoom.Queries.GetInventoryListForRate.Dto;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetInventoryListForRate
{
    public class GetInventoryListForRateQuery : IRequest<ResponseModel<List<InventoryDtoForRate>>>
    {
        public Guid HotelId { get; set; }
        public Guid RatePlanId { get; set; }
        public Guid RoomTypeId { get; set; }
    }
}
