using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRoom.Queries.GetRoomBeddingList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Command.UpdateRoomBedding
{
    public class UpdateRoomBeddingCommand : RoomBeddingListModel,IRequest<ResponseModel<string>>
    {
    }
}
