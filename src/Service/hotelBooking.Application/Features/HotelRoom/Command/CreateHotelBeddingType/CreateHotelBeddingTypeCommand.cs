using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Command.CreateHotelBeddingType
{
    public class CreateHotelBeddingTypeCommand : IRequest<ResponseModel<string>>
    {
        public List<HotelBeddingTypeCreateModel> BeddingList { get; set; }
    }

    public class HotelBeddingTypeCreateModel
    {
        public int? Occupancy { get; set; }
        public bool IsShared { get; set; } = false;
        public Guid HotelRoomTypeId { get; set; }
        public Guid BeddingTypeId { get; set; }
    }
}
