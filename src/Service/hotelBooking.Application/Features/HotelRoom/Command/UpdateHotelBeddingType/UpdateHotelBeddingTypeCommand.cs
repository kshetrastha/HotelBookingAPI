using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelBeddingType
{
    public class UpdateHotelBeddingTypeCommand : IRequest<ResponseModel<string>>
    {
        public List<HotelBeddingTypeUpdateModel> BeddingList { get; set; }
    }
    public class HotelBeddingTypeUpdateModel
    {
        public int? Occupancy { get; set; }
        public bool IsShared { get; set; }
        public Guid HotelRoomTypeId { get; set; }
        public Guid BeddingTypeId { get; set; }
        public Guid Id { get; set; }
        public bool IsProvided { get; set; }
    }
}
