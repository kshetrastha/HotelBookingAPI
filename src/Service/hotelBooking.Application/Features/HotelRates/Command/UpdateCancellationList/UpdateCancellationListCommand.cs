using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.RoomRates.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.UpdateCancellationList
{
    public class UpdateCancellationListCommand : HotelCancellationCreateModel, IRequest<ResponseModel<string>>
    {
        public List<Guid> Ids { get; set; }
        public List<Guid> HotelRoomTypeIds { get; set; }
    }
}
