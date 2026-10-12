using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.RoomRates.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.CreateHotelCancellation
{
    public class CreateHotelCancellationCommand : HotelCancellationCreateModel, IRequest<ResponseModel<string>>
    {
        public List<Guid> HotelRoomTypeIds { get; set; }
    }
}
