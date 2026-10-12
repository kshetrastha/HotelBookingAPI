using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomType
{
    public class CreateHotelRoomTypeCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int? RoomNumber { get; set; }
        public int? AvailableRooms { get; set; }
        public string? Description { get; set; }
        public Guid HotelDetailsId { get; set; }
        public List<HotelBeddingTypeDto> HotelBeddingType { get; set; } = new();
    }
}
