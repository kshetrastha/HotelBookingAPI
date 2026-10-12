using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetInventoryList
{
    public class GetInventoryListQuery : IRequest<ResponseModel<List<InventoryDto>>>
    {
        public Guid HotelId { get; set; }
    }
}
