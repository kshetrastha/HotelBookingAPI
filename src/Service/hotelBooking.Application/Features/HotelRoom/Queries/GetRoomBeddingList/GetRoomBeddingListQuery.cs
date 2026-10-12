using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRoom.Queries.GetRoomBeddingList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetRoomBeddingList
{
    public class GetRoomBeddingListQuery : IRequest<ResponseModel<RoomBeddingListModel>>
    {
        public Guid HotelId { get; set; }
    }
}
